using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SMIT.HR.Application.Abstractions.Authentication;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Infrastructure.Authentication;
using SMIT.HR.Infrastructure.Persistence;
using SMIT.HR.Infrastructure.Persistence.Repositories;

namespace SMIT.HR.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
        }

        services.AddDbContext<HrDbContext>(options =>
            options.UseSqlServer(
                connectionString,
                sqlOptions => sqlOptions.MigrationsAssembly(typeof(HrDbContext).Assembly.FullName)));

        var jwtOptions = BuildJwtOptions(configuration);
        var seedOptions = BuildSeedOptions(configuration);

        services.AddSingleton<IOptions<JwtOptions>>(Options.Create(jwtOptions));
        services.AddSingleton<IOptions<SeedOptions>>(Options.Create(seedOptions));

        services.AddScoped<SMIT.HR.Application.Abstractions.Persistence.IEmployeeRepository, SMIT.HR.Infrastructure.Persistence.Repositories.EmployeeRepository>();
        services.AddScoped<IEmployeeDocumentRepository, EmployeeDocumentRepository>();
        services.AddScoped<IEmployeeLifecycleMetadataRepository, EmployeeLifecycleMetadataRepository>();
        services.AddScoped<IApprovalWorkflowDefinitionRepository, ApprovalWorkflowDefinitionRepository>();
        services.AddScoped<IShiftRepository, ShiftRepository>();
        services.AddScoped<IWorkScheduleRepository, WorkScheduleRepository>();
        services.AddScoped<IAttendanceRecordRepository, AttendanceRecordRepository>();
        services.AddScoped<IAttendanceJustificationRepository, AttendanceJustificationRepository>();
        services.AddScoped<ILeaveTypeRepository, LeaveTypeRepository>();
        services.AddScoped<ILeaveBalanceRepository, LeaveBalanceRepository>();
        services.AddScoped<ILeaveRequestRepository, LeaveRequestRepository>();
        services.AddScoped<IHolidayRepository, HolidayRepository>();
        services.AddScoped<IEmploymentContractRepository, EmploymentContractRepository>();
        services.AddScoped<IPayrollGroupRepository, PayrollGroupRepository>();
        services.AddScoped<IPayrollPeriodRepository, PayrollPeriodRepository>();
        services.AddScoped<IPayrollRunRepository, PayrollRunRepository>();
        services.AddScoped<IPayslipRepository, PayslipRepository>();
        services.AddScoped<IWpsFileRepository, WpsFileRepository>();
        services.AddScoped<IBankExportBatchRepository, BankExportBatchRepository>();
        services.AddScoped<IPayrollRunCalculationSourceRepository, PayrollRunCalculationSourceRepository>();
        services.AddScoped<ISalaryComponentRepository, SalaryComponentRepository>();
        services.AddScoped<IEmployeeSalaryPackageRepository, EmployeeSalaryPackageRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IBranchRepository, BranchRepository>();
        services.AddScoped<IJobTitleRepository, JobTitleRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<HrDbContext>());
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<DatabaseInitializer>();

        return services;
    }

    public static async Task InitializeInfrastructureAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
        await initializer.InitializeAsync();
    }

    private static JwtOptions BuildJwtOptions(IConfiguration configuration)
    {
        return new JwtOptions
        {
            Issuer = configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT issuer is not configured."),
            Audience = configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT audience is not configured."),
            SigningKey = configuration["Jwt:SigningKey"] ?? throw new InvalidOperationException("JWT signing key is not configured."),
            ExpiryMinutes = int.TryParse(configuration["Jwt:ExpiryMinutes"], out var expiryMinutes) ? expiryMinutes : 60
        };
    }

    private static SeedOptions BuildSeedOptions(IConfiguration configuration)
    {
        return new SeedOptions
        {
            Enabled = bool.TryParse(configuration["SeedData:DefaultAdmin:Enabled"], out var enabled) ? enabled : true,
            Username = configuration["SeedData:DefaultAdmin:Username"] ?? "admin",
            Email = configuration["SeedData:DefaultAdmin:Email"] ?? "admin@smit.local",
            Password = configuration["SeedData:DefaultAdmin:Password"] ?? "Admin@123456",
            FirstName = configuration["SeedData:DefaultAdmin:FirstName"] ?? "System",
            LastName = configuration["SeedData:DefaultAdmin:LastName"] ?? "Administrator"
        };
    }
}
