using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Auth.Common;
using SMIT.HR.Application.Auth.Dtos;
using SMIT.HR.Application.Common.Exceptions;

namespace SMIT.HR.Application.Auth.Queries.GetCurrentUser;

public sealed record GetCurrentUserQuery(Guid UserId) : IQuery<AuthenticatedUserDto>;

public sealed class GetCurrentUserQueryValidator : AbstractValidator<GetCurrentUserQuery>
{
    public GetCurrentUserQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}

public sealed class GetCurrentUserQueryHandler : IQueryHandler<GetCurrentUserQuery, AuthenticatedUserDto>
{
    private readonly IUserRepository _userRepository;

    public GetCurrentUserQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<AuthenticatedUserDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdReadOnlyAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            throw new NotFoundException($"User '{request.UserId}' was not found.");
        }

        return user.ToDto();
    }
}
