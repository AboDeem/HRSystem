using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;

namespace SMIT.HR.Application.Organization.JobTitles.Commands.DeactivateJobTitle;

public sealed record DeactivateJobTitleCommand(Guid JobTitleId) : ICommand<bool>;

public sealed class DeactivateJobTitleCommandValidator : AbstractValidator<DeactivateJobTitleCommand>
{
    public DeactivateJobTitleCommandValidator()
    {
        RuleFor(x => x.JobTitleId).NotEmpty();
    }
}

public sealed class DeactivateJobTitleCommandHandler : ICommandHandler<DeactivateJobTitleCommand, bool>
{
    private readonly IJobTitleRepository _jobTitleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateJobTitleCommandHandler(IJobTitleRepository jobTitleRepository, IUnitOfWork unitOfWork)
    {
        _jobTitleRepository = jobTitleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeactivateJobTitleCommand request, CancellationToken cancellationToken)
    {
        var jobTitle = await _jobTitleRepository.GetByIdAsync(request.JobTitleId, cancellationToken);
        if (jobTitle is null)
        {
            throw new NotFoundException($"Job title '{request.JobTitleId}' was not found.");
        }

        jobTitle.Deactivate();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
