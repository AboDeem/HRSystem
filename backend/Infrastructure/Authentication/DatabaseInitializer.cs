using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SMIT.HR.Application.Abstractions.Authentication;
using SMIT.HR.Domain.Users;
using SMIT.HR.Domain.Users.Enums;
using SMIT.HR.Infrastructure.Persistence;

namespace SMIT.HR.Infrastructure.Authentication;

public sealed class DatabaseInitializer
{
    private readonly HrDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly SeedOptions _seedOptions;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(
        HrDbContext dbContext,
        IPasswordHasher passwordHasher,
        IOptions<SeedOptions> seedOptions,
        ILogger<DatabaseInitializer> logger)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _seedOptions = seedOptions.Value;
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.Database.MigrateAsync(cancellationToken);

        if (!_seedOptions.Enabled)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(_seedOptions.Password))
        {
            _logger.LogWarning(
                "SeedData:DefaultAdmin is enabled but no password is configured. Skipping admin seeding. " +
                "Set it via appsettings.Local.json or the SeedData__DefaultAdmin__Password environment variable.");
            return;
        }

        var email = _seedOptions.Email.Trim().ToLowerInvariant();
        var adminExists = await _dbContext.Users.AnyAsync(user => user.Email == email, cancellationToken);
        if (adminExists)
        {
            return;
        }

        var admin = AppUser.Create(
            _seedOptions.Username,
            _seedOptions.Email,
            _passwordHasher.Hash(_seedOptions.Password),
            _seedOptions.FirstName,
            _seedOptions.LastName,
            ApplicationUserRole.Admin,
            null);

        await _dbContext.Users.AddAsync(admin, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
