using FluentValidation;
using SMIT.HR.Application.Abstractions.Authentication;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Auth.Common;
using SMIT.HR.Application.Auth.Dtos;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Domain.Users;
using SMIT.HR.Domain.Users.Enums;

namespace SMIT.HR.Application.Auth.Commands.RegisterUser;

public sealed record RegisterUserCommand(
    string Username,
    string Email,
    string Password,
    string FirstName,
    string LastName,
    ApplicationUserRole Role,
    Guid? EmployeeId) : ICommand<AuthenticatedUserDto>;

public sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MinimumLength(4).MaximumLength(50);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit.");
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
    }
}

public sealed class RegisterUserCommandHandler : ICommandHandler<RegisterUserCommand, AuthenticatedUserDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterUserCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthenticatedUserDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        if (await _userRepository.ExistsByEmailAsync(request.Email, null, cancellationToken))
        {
            throw new ConflictException($"Email '{request.Email}' is already registered.");
        }

        if (await _userRepository.ExistsByUsernameAsync(request.Username, null, cancellationToken))
        {
            throw new ConflictException($"Username '{request.Username}' is already registered.");
        }

        var passwordHash = _passwordHasher.Hash(request.Password);
        var user = AppUser.Create(
            request.Username,
            request.Email,
            passwordHash,
            request.FirstName,
            request.LastName,
            request.Role,
            request.EmployeeId);

        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return user.ToDto();
    }
}
