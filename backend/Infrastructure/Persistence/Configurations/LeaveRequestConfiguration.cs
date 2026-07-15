using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMIT.HR.Domain.Leave;

namespace SMIT.HR.Infrastructure.Persistence.Configurations;

public sealed class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
{
    public void Configure(EntityTypeBuilder<LeaveRequest> builder)
    {
        builder.ToTable("LeaveRequests");

        builder.HasKey(request => request.Id);

        builder.Property(request => request.EmployeeId)
            .IsRequired();

        builder.Property(request => request.LeaveTypeId)
            .IsRequired();

        builder.Property(request => request.StartDate)
            .IsRequired();

        builder.Property(request => request.EndDate)
            .IsRequired();

        builder.Property(request => request.TotalDays)
            .HasPrecision(9, 2)
            .IsRequired();

        builder.Property(request => request.Notes)
            .HasMaxLength(1000);

        builder.Property(request => request.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(request => request.CreatedAtUtc)
            .IsRequired();

        builder.Property(request => request.ModifiedAtUtc);

        builder.HasIndex(request => new { request.EmployeeId, request.StartDate, request.EndDate });

        builder.HasIndex(request => request.LeaveTypeId);

        builder.HasOne<SMIT.HR.Domain.Employees.Employee>()
            .WithMany()
            .HasForeignKey(request => request.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<LeaveType>()
            .WithMany()
            .HasForeignKey(request => request.LeaveTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
