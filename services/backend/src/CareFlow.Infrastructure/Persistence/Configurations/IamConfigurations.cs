using CareFlow.Domain.Iam;
using CareFlow.Domain.Org;
using CareFlow.Domain.Regional;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CareFlow.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.ToTable("users", "iam");
        b.HasKey(x => x.Id).HasName("pk_users");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.OidcSubject).HasColumnName("oidc_subject").HasMaxLength(128).IsRequired();
        b.Property(x => x.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
        b.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(150).IsRequired();
        b.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true).IsRequired();
        b.Property(x => x.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false).IsRequired();
        b.Property(x => x.DeletedAtUtc).HasColumnName("deleted_at_utc");
        b.Property(x => x.DeletedBy).HasColumnName("deleted_by");

        b.HasIndex(x => x.OidcSubject).IsUnique().HasFilter("is_deleted = false").HasDatabaseName("uq_users_oidc_subject_active");
        b.HasIndex(x => x.Email).IsUnique().HasFilter("is_deleted = false").HasDatabaseName("uq_users_email_active");
    }
}

public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> b)
    {
        b.ToTable("roles", "iam", t =>
            t.HasCheckConstraint("ck_roles_scope_level", "scope_level IN ('Platform', 'Region', 'Hospital', 'Dept')"));
        b.HasKey(x => x.Id).HasName("pk_roles");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.Code).HasColumnName("code").HasMaxLength(64).IsRequired();
        b.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        b.Property(x => x.ScopeLevel).HasColumnName("scope_level").HasMaxLength(24).IsRequired();
        b.HasIndex(x => x.Code).IsUnique().HasDatabaseName("uq_roles_code");
    }
}

public sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> b)
    {
        b.ToTable("permissions", "iam");
        b.HasKey(x => x.Id).HasName("pk_permissions");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.Code).HasColumnName("code").HasMaxLength(96).IsRequired();
        b.Property(x => x.Module).HasColumnName("module").HasMaxLength(48).IsRequired();
        b.Property(x => x.Description).HasColumnName("description");
        b.HasIndex(x => x.Code).IsUnique().HasDatabaseName("uq_permissions_code");
    }
}

public sealed class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> b)
    {
        b.ToTable("role_permissions", "iam");
        b.HasKey(x => new { x.RoleId, x.PermissionId }).HasName("pk_role_permissions");
        b.Property(x => x.RoleId).HasColumnName("role_id");
        b.Property(x => x.PermissionId).HasColumnName("permission_id");

        b.HasOne<Role>().WithMany().HasForeignKey(x => x.RoleId)
            .HasConstraintName("fk_role_permissions_role").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Permission>().WithMany().HasForeignKey(x => x.PermissionId)
            .HasConstraintName("fk_role_permissions_permission").OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class UserRoleAssignmentConfiguration : IEntityTypeConfiguration<UserRoleAssignment>
{
    public void Configure(EntityTypeBuilder<UserRoleAssignment> b)
    {
        b.ToTable("user_role_assignments", "iam", t =>
            t.HasCheckConstraint("ck_ura_expiry_after_assign", "expires_at_utc IS NULL OR expires_at_utc > assigned_at_utc"));
        b.HasKey(x => x.Id).HasName("pk_user_role_assignments");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        b.Property(x => x.RoleId).HasColumnName("role_id").IsRequired();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id");
        b.Property(x => x.DepartmentId).HasColumnName("department_id");
        b.Property(x => x.RegionId).HasColumnName("region_id");
        b.Property(x => x.AssignedAtUtc).HasColumnName("assigned_at_utc").IsRequired();
        b.Property(x => x.ExpiresAtUtc).HasColumnName("expires_at_utc");

        b.HasOne<User>().WithMany().HasForeignKey(x => x.UserId)
            .HasConstraintName("fk_ura_user").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Role>().WithMany().HasForeignKey(x => x.RoleId)
            .HasConstraintName("fk_ura_role").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_ura_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId)
            .HasConstraintName("fk_ura_department").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Region>().WithMany().HasForeignKey(x => x.RegionId)
            .HasConstraintName("fk_ura_region").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.UserId, x.HospitalId }).HasDatabaseName("ix_ura_user_hospital");
        b.HasIndex(x => new { x.UserId, x.RoleId, x.HospitalId, x.DepartmentId, x.RegionId })
            .IsUnique().AreNullsDistinct(false).HasDatabaseName("uq_ura_scoped_assignment");
    }
}
