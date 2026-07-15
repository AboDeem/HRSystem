using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Employees.Documents;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class EmployeeDocumentConfiguration : IEntityTypeConfiguration<EmployeeDocument>
{
    public void Configure(EntityTypeBuilder<EmployeeDocument> builder)
    {
        builder.ToTable("EmployeeDocuments");

        builder.HasKey(document => document.Id);

        builder.Property(document => document.EmployeeId)
            .IsRequired();

        builder.Property(document => document.DocumentType)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(document => document.ReferenceNumber)
            .HasMaxLength(80)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(document => document.IssueDate);

        builder.Property(document => document.ExpiryDate);

        builder.Property(document => document.IssuingAuthority)
            .HasMaxLength(200);

        builder.Property(document => document.Notes)
            .HasMaxLength(1000);

        builder.Property(document => document.FileName)
            .HasMaxLength(260);

        builder.Property(document => document.FilePath)
            .HasMaxLength(500);

        builder.Property(document => document.StorageReference)
            .HasMaxLength(200);

        builder.Property(document => document.IsActive)
            .IsRequired();

        builder.Property(document => document.CreatedAtUtc)
            .IsRequired();

        builder.Property(document => document.ModifiedAtUtc);

        builder.HasIndex(document => document.EmployeeId);

        builder.HasIndex(document => new { document.EmployeeId, document.DocumentType });

        builder.HasIndex(document => document.ExpiryDate);

        builder.HasOne<SMIT.HR.Domain.Employees.Employee>()
            .WithMany()
            .HasForeignKey(document => document.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
