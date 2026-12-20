using CareFlow.Domain.Common;

namespace CareFlow.Domain.Governance;

public class IntegrationConfig : SoftDeletableEntity
{
    public Guid HospitalId { get; set; }
    public string Protocol { get; set; } = "FHIR_R4"; // FHIR_R4, HL7_V2, REST, Webhook, DICOM
    public string EndpointUrl { get; set; } = string.Empty;
    public string? AllowedCidrsJson { get; set; }
    public string? SecretArn { get; set; }
    public bool IsEnabled { get; set; }
}

public class SyncJob : EntityBase
{
    public Guid HospitalId { get; set; }
    public Guid? IntegrationConfigId { get; set; }
    public string JobType { get; set; } = string.Empty;
    public string Status { get; set; } = "Queued"; // Queued, Running, Succeeded, PartialSuccess, Failed
    public int RecordsAccepted { get; set; }
    public int RecordsRejected { get; set; }
    public string? QualitySummaryJson { get; set; }
    public DateTimeOffset RunAtUtc { get; set; }
}

public class AuditLog : EntityBase
{
    public Guid? HospitalId { get; set; }
    public Guid? ActorUserId { get; set; }
    public string ChainPartitionId { get; set; } = string.Empty; // DB generated column: COALESCE(hospital_id::text, 'PLATFORM')
    public long ChainSeq { get; set; }
    public string ActorType { get; set; } = "User"; // User, SystemJob, ServiceIntegration, AnonymousAuth
    public string? ActorLabel { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public Guid? EntityId { get; set; }
    public string? MetadataJson { get; set; }
    public string MetadataJcsSha256 { get; set; } = string.Empty;
    public string HashAlgo { get; set; } = "SHA256"; // SHA256, HMAC-SHA256
    public string? HmacKeyVersion { get; set; }
    public string PrevEntryHash { get; set; } = string.Empty;
    public string EntryHash { get; set; } = string.Empty;
    public DateTimeOffset OccurredAtUtc { get; set; }
}

public class ConsentRecord : EntityBase
{
    public Guid HospitalId { get; set; }
    public Guid? PatientId { get; set; }
    public string ConsentScope { get; set; } = string.Empty;
    public DateTimeOffset GrantedAtUtc { get; set; }
    public DateTimeOffset? RevokedAtUtc { get; set; }
}
