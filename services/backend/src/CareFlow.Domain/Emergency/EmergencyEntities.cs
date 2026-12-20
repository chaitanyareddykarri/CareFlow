using CareFlow.Domain.Common;

namespace CareFlow.Domain.Emergency;

public class Ambulance : SoftDeletableEntity
{
    public Guid? HomeHospitalId { get; set; }
    public string VehicleCode { get; set; } = string.Empty;
    public string CapabilityTier { get; set; } = "ALS"; // BLS, ALS, MICU, Neonatal
    public string OperationalStatus { get; set; } = "Available"; // Available, Dispatched, Maintenance, Offline
}

public class AmbulanceGpsLog : EntityBase
{
    public Guid AmbulanceId { get; set; }
    public Guid? ActiveDispatchId { get; set; }
    public decimal Lat { get; set; }
    public decimal Lng { get; set; }
    public DateTimeOffset RecordedAtUtc { get; set; }
}

public class DispatchRecord : EntityBase
{
    public Guid AmbulanceId { get; set; }
    public Guid? TransferRecordId { get; set; }
    public Guid DispatchedByUserId { get; set; }
    public Guid? SourceHospitalId { get; set; }
    public Guid? ReceivingHospitalId { get; set; }
    public string DispatchStatus { get; set; } = "Requested"; // Requested, Dispatched, EnRoute, Arrived, HandedOver, Cancelled
    public DateTimeOffset? EtaUtc { get; set; }
    public DateTimeOffset? PreArrivalSentAtUtc { get; set; }
    public uint RowVersion { get; set; } // Mapped to PostgreSQL xmin
}

public class HandoverRecord : EntityBase
{
    public Guid DispatchRecordId { get; set; }
    public Guid ReceivingHospitalId { get; set; }
    public Guid ReceivedByUserId { get; set; }
    public string HandoverNotesEnc { get; set; } = string.Empty;
    public string EncKeyVersion { get; set; } = string.Empty;
    public string? AttachmentS3Key { get; set; }
    public DateTimeOffset HandedOverAtUtc { get; set; }
}
