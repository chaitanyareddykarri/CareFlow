using CareFlow.Domain.Regional;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CareFlow.Infrastructure.Persistence.Configurations;

public sealed class RegionConfiguration : IEntityTypeConfiguration<Region>
{
    public void Configure(EntityTypeBuilder<Region> b)
    {
        b.ToTable("regions", "regional");
        b.HasKey(x => x.Id).HasName("pk_regions");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.RegionCode).HasColumnName("region_code").HasMaxLength(32).IsRequired();
        b.Property(x => x.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
        b.Property(x => x.BoundaryGeoJson).HasColumnName("boundary_geojson").HasColumnType("jsonb");
        b.HasIndex(x => x.RegionCode).IsUnique().HasDatabaseName("uq_regions_code");
    }
}

public sealed class RegionalSnapshotConfiguration : IEntityTypeConfiguration<RegionalSnapshot>
{
    public void Configure(EntityTypeBuilder<RegionalSnapshot> b)
    {
        b.ToTable("regional_snapshots", "regional", t =>
            t.HasCheckConstraint("ck_regional_snapshots_nonneg", "total_hospitals >= 0 AND total_available_beds >= 0 AND aggregated_demand >= 0"));
        b.HasKey(x => x.Id).HasName("pk_regional_snapshots");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.RegionId).HasColumnName("region_id").IsRequired();
        b.Property(x => x.SnapshotDate).HasColumnName("snapshot_date").IsRequired();
        b.Property(x => x.TotalHospitals).HasColumnName("total_hospitals").IsRequired();
        b.Property(x => x.TotalAvailableBeds).HasColumnName("total_available_beds").IsRequired();
        b.Property(x => x.AggregatedDemand).HasColumnName("aggregated_demand").IsRequired();
        b.Property(x => x.SuppressedSmallCells).HasColumnName("suppressed_small_cells").HasDefaultValue(false).IsRequired();

        b.HasOne<Region>().WithMany().HasForeignKey(x => x.RegionId)
            .HasConstraintName("fk_regional_snapshots_region").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.RegionId, x.SnapshotDate }).IsUnique().HasDatabaseName("uq_regional_snapshots_region_date");
    }
}
