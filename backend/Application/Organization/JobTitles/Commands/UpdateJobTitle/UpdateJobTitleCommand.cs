using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Organization.Common;
using SMIT.HR.Application.Organization.Dtos;

namespace SMIT.HR.Application.Organization.JobTitles.Commands.UpdateJobTitle;

public sealed record UpdateJobTitleCommand(
    Guid JobTitleId,
    string Code,
    string NameEnglish,
    string NameArabic,
    string? Description,
    bool IsActive) : ICommand<JobTitleDto>;

public sealed class UpdateJobTitleCommandValidator : AbstractValidator<UpdateJobTitleCommand>
{
    public UpdateJobTitleCommandValidator()
    {
        RuleFor(x => x.JobTitleId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
        RuleFor(x => x.NameEnglish).NotEmpty().MaximumLength(150);
        RuleFor(x => x.NameArabic).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}

public sealed class UpdateJobTitleCommandHandler : ICommandHandler<UpdateJobTitleCommand, JobTitleDto>
{
    private readonly IJobTitleRepository _jobTitleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateJobTitleCommandHandler(IJobTitleRepository jobTitleRepository, IUnitOfWork unitOfWork)
    {
        _jobTitleRepository = jobTitleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<JobTitleDto> Handle(UpdateJobTitleCommand request, CancellationToken cancellationToken)
    {
        var jobTitle = await _jobTitleRepository.GetByIdAsync(request.JobTitleId, cancellationToken);
        if (jobTitle is null)
        {
            throw new NotFoundException($"Job title '{request.JobTitleId}' was not found.");
        }

        if (await _jobTitleRepository.ExistsByCodeAsync(request.Code, request.JobTitleId, cancellationToken))
        {
            throw new ConflictException($"Job title code '{request.Code}' already exists.");
        }

        jobTitle.UpdateDetails(request.Code, request.NameEnglish, request.NameArabic, request.Description);
        if (request.IsActive)
        {
            jobTitle.Activate();
        }
        else
        {
            jobTitle.Deactivate();
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return jobTitle.ToDto();
    }
}
