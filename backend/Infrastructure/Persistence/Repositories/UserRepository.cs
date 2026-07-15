using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Domain.Users;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly HrDbContext _dbContext;

    public UserRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(AppUser user, CancellationToken cancellationToken)
    {
        return _dbContext.Users.AddAsync(user, cancellationToken).AsTask();
    }

    public Task<bool> ExistsByEmailAsync(string email, Guid? excludeUserId, CancellationToken cancellationToken)
    {
        var normalizedEmail = Normalize(email);

        return _dbContext.Users.AnyAsync(
            user => user.Email == normalizedEmail
                    && (!excludeUserId.HasValue || user.Id != excludeUserId.Value),
            cancellationToken);
    }

    public Task<bool> ExistsByUsernameAsync(string username, Guid? excludeUserId, CancellationToken cancellationToken)
    {
        var normalizedUsername = Normalize(username);

        return _dbContext.Users.AnyAsync(
            user => user.Username == normalizedUsername
                    && (!excludeUserId.HasValue || user.Id != excludeUserId.Value),
            cancellationToken);
    }

    public Task<AppUser?> GetByEmailOrUsernameAsync(string emailOrUsername, CancellationToken cancellationToken)
    {
        var normalizedValue = Normalize(emailOrUsername);

        return _dbContext.Users.SingleOrDefaultAsync(
            user => user.Email == normalizedValue || user.Username == normalizedValue,
            cancellationToken);
    }

    public Task<AppUser?> GetByIdReadOnlyAsync(Guid userId, CancellationToken cancellationToken)
    {
        return _dbContext.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(user => user.Id == userId, cancellationToken);
    }

    private static string Normalize(string value)
    {
        return value.Trim().ToLowerInvariant();
    }
}
