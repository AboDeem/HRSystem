using System.Data;
using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Domain.Approvals;
using SMIT.HR.Domain.Attendance;
using SMIT.HR.Domain.Common;
using SMIT.HR.Domain.Employees;
using SMIT.HR.Domain.Employees.Documents;
using SMIT.HR.Domain.Employees.Lifecycle;
using SMIT.HR.Domain.EmploymentContracts;
using SMIT.HR.Domain.Leave;
using SMIT.HR.Domain.Organization;
using SMIT.HR.Domain.Payroll;
using SMIT.HR.Domain.Payroll.BankExports;
using SMIT.HR.Domain.Payroll.Payslips;
using SMIT.HR.Domain.Payroll.PayrollRuns;
using SMIT.HR.Domain.Payroll.Wps;
using SMIT.HR.Domain.Users;

namespace SMIT.HR.Infrastructure.Persistence;

public sealed class HrDbContext : DbContext, IUnitOfWork
{
    public HrDbContext(DbContextOptions<HrDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<EmployeeDocument> EmployeeDocuments => Set<EmployeeDocument>();

    public DbSet<EmployeeLifecycleMetadata> EmployeeLifecycleMetadata => Set<EmployeeLifecycleMetadata>();

    public DbSet<ApprovalWorkflowDefinition> ApprovalWorkflowDefinitions => Set<ApprovalWorkflowDefinition>();

    public DbSet<ApprovalWorkflowStepDefinition> ApprovalWorkflowStepDefinitions => Set<ApprovalWorkflowStepDefinition>();

    public DbSet<ApprovalStepHistory> ApprovalStepHistory => Set<ApprovalStepHistory>();

    public DbSet<Shift> Shifts => Set<Shift>();

    public DbSet<WorkSchedule> WorkSchedules => Set<WorkSchedule>();

    public DbSet<WorkScheduleRestDay> WorkScheduleRestDays => Set<WorkScheduleRestDay>();

    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();

    public DbSet<AttendanceJustification> AttendanceJustifications => Set<AttendanceJustification>();

    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();

    public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();

    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();

    public DbSet<Holiday> Holidays => Set<Holiday>();

    public DbSet<EmploymentContract> EmploymentContracts => Set<EmploymentContract>();

    public DbSet<PayrollGroup> PayrollGroups => Set<PayrollGroup>();

    public DbSet<PayrollPeriod> PayrollPeriods => Set<PayrollPeriod>();

    public DbSet<PayrollRun> PayrollRuns => Set<PayrollRun>();

    public DbSet<PayrollRunEmployee> PayrollRunEmployees => Set<PayrollRunEmployee>();

    public DbSet<PayrollRunLine> PayrollRunLines => Set<PayrollRunLine>();

    public DbSet<Payslip> Payslips => Set<Payslip>();

    public DbSet<PayslipLine> PayslipLines => Set<PayslipLine>();

    public DbSet<WpsFile> WpsFiles => Set<WpsFile>();

    public DbSet<WpsFileLine> WpsFileLines => Set<WpsFileLine>();

    public DbSet<BankExportBatch> BankExportBatches => Set<BankExportBatch>();

    public DbSet<BankExportLine> BankExportLines => Set<BankExportLine>();

    public DbSet<SalaryComponent> SalaryComponents => Set<SalaryComponent>();

    public DbSet<EmployeeSalaryPackage> EmployeeSalaryPackages => Set<EmployeeSalaryPackage>();

    public DbSet<EmployeeSalaryPackageComponent> EmployeeSalaryPackageComponents => Set<EmployeeSalaryPackageComponent>();

    public DbSet<Department> Departments => Set<Department>();

    public DbSet<Branch> Branches => Set<Branch>();

    public DbSet<JobTitle> JobTitles => Set<JobTitle>();

    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HrDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        // Audit timestamps are applied centrally so entities stay focused on business rules.
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.MarkCreated(utcNow);
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.MarkModified(utcNow);
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    public async Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken)
    {
        var strategy = Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            // Serializable isolation takes a range lock on the overlap check so a concurrent
            // transaction cannot insert into the same range until this one commits or rolls back.
            await using var transaction = await Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

            var result = await operation(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return result;
        });
    }
}
