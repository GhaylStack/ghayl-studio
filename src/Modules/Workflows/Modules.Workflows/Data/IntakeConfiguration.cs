using GhaylStudio.Modules.Workflows.Domain;
using Microsoft.EntityFrameworkCore;

namespace GhaylStudio.Modules.Workflows.Data;

internal static class IntakeConfiguration
{
    internal static void Configure(ModelBuilder modelBuilder)
    {
        var records = modelBuilder.Entity<Intake>();
        records.Ignore(x => x.DomainEvents);
        records.HasIndex(x => new { x.TenantId, x.RequesterId, x.SubmissionKey }).IsUnique();
        records.HasIndex(x => new { x.TenantId, x.RequestId }).IsUnique();
        records.HasOne<WorkflowRequest>().WithMany().HasForeignKey(x => new { x.TenantId, x.RequestId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        records.HasIndex(x => new { x.TenantId, x.CollectionId, x.Edition });
        records.HasOne<Intake>().WithMany().HasForeignKey(x => new { x.TenantId, x.PreviousId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        records.Property(x => x.FieldsJson).HasColumnType("jsonb");
        records.HasOne<Intake>().WithMany().HasForeignKey(x => new { x.TenantId, x.FormId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
    }
}
