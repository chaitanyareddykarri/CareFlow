using CareFlow.Domain.Common;

namespace CareFlow.Domain.Coordination;

public class ReferralRequest : EntityBase
{
    public Guid SourceHospitalId { get; set; }
    public Guid TargetHospitalId { get; set; }
    public Guid? EncounterId { get; set; }
    public string RequiredDeptCode { get; set; } = string.Empty;
    public string Urgency { get; set; } = "Urgent"; // Routine, Urgent, Critical, Emergency
    public string Status { get; set; } = CareFlowDomainConstants.ReferralStatuses.PendingConfirmation;
    public string? ClinicalSummaryEnc { get; set; }
    public string? EncKeyVersion { get; set; }
    public Guid? ConfirmedBedId { get; set; }
    public Guid? ConfirmedByUserId { get; set; }
    public DateTimeOffset? ConfirmedAtUtc { get; set; }
    public DateTimeOffset? ReservationExpiresAtUtc { get; set; }
    public DateTimeOffset? ReservationReleasedAtUtc { get; set; }
    public Guid? UnderReviewByUserId { get; set; }
    public DateTimeOffset? UnderReviewAtUtc { get; set; }
    public Guid? RejectedByUserId { get; set; }
    public string? RejectionReason { get; set; }
    public Guid? CancelledByUserId { get; set; }
    public DateTimeOffset? CancelledAtUtc { get; set; }
    public string? CancellationReason { get; set; }
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public uint RowVersion { get; set; } // Mapped to PostgreSQL xmin
}

public class TransferRecord : EntityBase
{
    public Guid ReferralRequestId { get; set; }
    public Guid SourceHospitalId { get; set; }
    public Guid ReceivingHospitalId { get; set; }
    public Guid ConfirmedByUserId { get; set; }
    public Guid ConfirmedBedId { get; set; }
    public Guid InitiatedByUserId { get; set; }
    public string Status { get; set; } = CareFlowDomainConstants.TransferStatuses.Initiated;
    public DateTimeOffset ConfirmedAtUtc { get; set; }
    public DateTimeOffset InitiatedAtUtc { get; set; }
    public DateTimeOffset? InTransitAtUtc { get; set; }
    public DateTimeOffset? HandoverPendingAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
    public DateTimeOffset? CancelledAtUtc { get; set; }
    public string? CancellationReason { get; set; }
    public uint RowVersion { get; set; } // Mapped to PostgreSQL xmin
}
