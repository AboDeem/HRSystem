using SMIT.HR.Domain.Users;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IUserRepository
{
    Task AddAsync(AppUser user, CancellationToken cancellationToken);

    Task<bool> ExistsByEmailAsync(string email, Guid? excludeUserId, CancellationToken cancellationToken);

    Task<bool> ExistsByUsernameAsync(string username, Guid? excludeUserId, CancellationToken cancellationToken);

    Task<AppUser?> GetByEmailOrUsernameAsync(string emailOrUsername, CancellationToken cancellationToken);

    Task<AppUser?> GetByIdReadOnlyAsync(Guid userId, CancellationToken cancellationToken);
}
