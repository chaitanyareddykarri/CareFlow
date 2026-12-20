using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using CareFlow.Application.Audit;
using CareFlow.Domain.Common;
using CareFlow.Domain.Governance;
using CareFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CareFlow.Infrastructure.Audit;

/// <summary>
/// Implements serialized per-hospital (+ PLATFORM) SHA-256/HMAC-SHA256 hash-chained audit logging.
/// Must execute within an active database transaction (managed by RlsExecutionScope or caller tx).
/// </summary>
public sealed class AuditService(CareFlowDbContext dbContext) : IAuditService
{
    public async Task<Guid> AppendAuditLogAsync(AuditEntryRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var id = UuidV7.New();
        var occurredAt = (request.OccurredAtUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();
        var partitionId = request.HospitalId?.ToString() ?? "PLATFORM";

        var canonicalMetadataJson = CanonicalizeJson(request.Metadata);
        var metadataJcsSha256 = Sha256Hex(canonicalMetadataJson);

        var (nextSeq, prevHash) = await AcquireChainHeadAsync("governance.audit_logs", partitionId, cancellationToken);

        const string hashAlgo = "SHA256";
        const string? keyVersion = null;

        var canonicalPayload = BuildAuditCanonicalPayload(
            partitionId,
            nextSeq,
            prevHash,
            id,
            occurredAt,
            request.HospitalId,
            request.ActorType,
            request.ActorUserId,
            request.Action,
            request.EntityType,
            request.EntityId,
            metadataJcsSha256,
            hashAlgo,
            keyVersion);

        var entryHash = Sha256Hex(canonicalPayload);

        var entry = new AuditLog
        {
            Id = id,
            HospitalId = request.HospitalId,
            ActorUserId = request.ActorUserId,
            ChainSeq = nextSeq,
            ActorType = request.ActorType,
            ActorLabel = request.ActorLabel,
            Action = request.Action,
            EntityType = request.EntityType,
            EntityId = request.EntityId,
            MetadataJson = canonicalMetadataJson,
            MetadataJcsSha256 = metadataJcsSha256,
            HashAlgo = hashAlgo,
            HmacKeyVersion = keyVersion,
            PrevEntryHash = prevHash,
            EntryHash = entryHash,
            OccurredAtUtc = occurredAt
        };

        dbContext.AuditLogs.Add(entry);
        await dbContext.SaveChangesAsync(cancellationToken);
        return id;
    }

    public async Task<bool> VerifyPartitionChainAsync(string chainPartitionId, CancellationToken cancellationToken = default)
    {
        var entries = await dbContext.AuditLogs
            .AsNoTracking()
            .Where(x => x.ChainPartitionId == chainPartitionId)
            .OrderBy(x => x.ChainSeq)
            .ToListAsync(cancellationToken);

        if (entries.Count == 0)
            return true;

        var expectedPrev = ComputeGenesisHash("governance.audit_logs", chainPartitionId);
        long expectedSeq = 1;

        foreach (var e in entries)
        {
            if (e.ChainSeq != expectedSeq || e.PrevEntryHash != expectedPrev)
                return false;

            var payload = BuildAuditCanonicalPayload(
                e.ChainPartitionId,
                e.ChainSeq,
                e.PrevEntryHash,
                e.Id,
                e.OccurredAtUtc.ToUniversalTime(),
                e.HospitalId,
                e.ActorType,
                e.ActorUserId,
                e.Action,
                e.EntityType,
                e.EntityId,
                e.MetadataJcsSha256,
                e.HashAlgo,
                e.HmacKeyVersion);

            var recomputed = Sha256Hex(payload);
            if (!string.Equals(recomputed, e.EntryHash, StringComparison.Ordinal))
                return false;

            expectedPrev = e.EntryHash;
            expectedSeq++;
        }

        return true;
    }

    private async Task<(long NextSeq, string PrevHash)> AcquireChainHeadAsync(
        string tableName,
        string partitionId,
        CancellationToken cancellationToken)
    {
        var conn = dbContext.Database.GetDbConnection();
        if (conn.State != System.Data.ConnectionState.Open)
            await conn.OpenAsync(cancellationToken);

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT next_seq, prev_hash FROM governance.acquire_chain_head(@p_table, @p_part);";
        cmd.Parameters.Add(new NpgsqlParameter("p_table", tableName));
        cmd.Parameters.Add(new NpgsqlParameter("p_part", partitionId));

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("Failed to acquire audit chain head.");

        return (reader.GetInt64(0), reader.GetString(1));
    }

    public static string ComputeGenesisHash(string tableName, string partitionId) =>
        Sha256Hex($"CAREFLOW_GENESIS_V1|{tableName}|{partitionId}");

    public static string BuildAuditCanonicalPayload(
        string chainPartitionId,
        long chainSeq,
        string prevEntryHash,
        Guid id,
        DateTimeOffset occurredAtUtc,
        Guid? hospitalId,
        string actorType,
        Guid? actorUserId,
        string action,
        string entityType,
        Guid? entityId,
        string metadataJcsSha256,
        string hashAlgo,
        string? hmacKeyVersion)
    {
        var ts = occurredAtUtc.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.ffffffZ", CultureInfo.InvariantCulture);
        return string.Join('|',
            "v1",
            chainPartitionId,
            chainSeq.ToString(CultureInfo.InvariantCulture),
            prevEntryHash,
            id.ToString(),
            ts,
            hospitalId?.ToString() ?? string.Empty,
            actorType,
            actorUserId?.ToString() ?? string.Empty,
            action,
            entityType,
            entityId?.ToString() ?? string.Empty,
            metadataJcsSha256,
            hashAlgo,
            hmacKeyVersion ?? string.Empty);
    }

    public static string CanonicalizeJson(object? metadata)
    {
        if (metadata is null)
            return "{}";
        var raw = metadata is string s ? s : JsonSerializer.Serialize(metadata);
        var node = JsonNode.Parse(raw);
        return WriteSortedNode(node);
    }

    private static string WriteSortedNode(JsonNode? node)
    {
        if (node is null) return "null";
        if (node is JsonObject obj)
        {
            var ordered = obj.OrderBy(kv => kv.Key, StringComparer.Ordinal)
                .Select(kv => $"{JsonSerializer.Serialize(kv.Key)}:{WriteSortedNode(kv.Value)}");
            return "{" + string.Join(",", ordered) + "}";
        }
        if (node is JsonArray arr)
        {
            return "[" + string.Join(",", arr.Select(WriteSortedNode)) + "]";
        }
        return node.ToJsonString();
    }

    public static string Sha256Hex(string utf8Input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(utf8Input));
        return Convert.ToHexStringLower(bytes);
    }
}
