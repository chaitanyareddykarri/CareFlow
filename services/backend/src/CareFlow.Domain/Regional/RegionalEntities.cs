using CareFlow.Domain.Common;

namespace CareFlow.Domain.Regional;

public class Region : EntityBase
{
    public string RegionCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? BoundaryGeoJson { get; set; }
}

public class RegionalSnapshot : EntityBase
{
    public Guid RegionId { get; set; }
    public DateOnly SnapshotDate { get; set; }
    public int TotalHospitals { get; set; }
    public int TotalAvailableBeds { get; set; }
    public int AggregatedDemand { get; set; }
    public bool SuppressedSmallCells { get; set; }
}
