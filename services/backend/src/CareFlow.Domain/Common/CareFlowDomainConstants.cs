namespace CareFlow.Domain.Common;

public static class CareFlowDomainConstants
{
    public static readonly string[] CanonicalRoles =
    [
        "SUPER_ADMIN", "REGIONAL_AUTHORITY", "HOSPITAL_ADMIN", "HOSPITAL_COORDINATOR",
        "PMO", "DEPARTMENT_HEAD", "DATA_ANALYST", "DOCTOR_NURSE",
        "AMBULANCE_TEAM", "DISPATCHER", "COMMAND_CENTRE_OPERATOR", "SYSTEM_ADMIN"
    ];

    public static class BedStatuses
    {
        public const string Available = "Available";
        public const string Reserved = "Reserved";
        public const string Occupied = "Occupied";
        public const string Maintenance = "Maintenance";
    }

    public static class ReadinessStates
    {
        public const string Available = "Available";
        public const string Constrained = "Constrained";
        public const string Unavailable = "Unavailable";
        public const string Stale = "Stale";
        public const string Unverified = "Unverified";
    }

    public static class ReferralStatuses
    {
        public const string PendingConfirmation = "PendingConfirmation";
        public const string UnderReview = "UnderReview";
        public const string AcceptedConfirmed = "AcceptedConfirmed";
        public const string Rejected = "Rejected";
        public const string Expired = "Expired";
        public const string Cancelled = "Cancelled";
    }

    public static class TransferStatuses
    {
        public const string Initiated = "Initiated";
        public const string InTransit = "InTransit";
        public const string HandoverPending = "HandoverPending";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";
    }

    public static class EncounterTypes
    {
        public const string Opd = "OPD";
        public const string Inpatient = "Inpatient";
        public const string Emergency = "Emergency";
    }

    public static class TenantScopes
    {
        public const string AuthBootstrap = "AuthBootstrap";
        public const string Hospital = "Hospital";
        public const string HospitalDiscovery = "HospitalDiscovery";
        public const string Regional = "Regional";
        public const string RegionalAggregation = "RegionalAggregation";
        public const string SystemSweep = "SystemSweep";
        public const string AiModelSync = "AiModelSync";
        public const string AiBatchTraining = "AiBatchTraining";
        public const string PlatformAdmin = "PlatformAdmin";
    }
}
