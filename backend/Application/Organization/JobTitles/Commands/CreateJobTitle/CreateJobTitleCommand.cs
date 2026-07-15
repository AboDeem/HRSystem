using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Organization.Common;
using SMIT.HR.Application.Organization.Dtos;
using SMIT.HR.Domain.Organization;

namespace SMIT.HR.Application.Organization.JobTitles.Commands.CreateJobTitle;

public sealed record CreateJobTitleCommand(
    string Code,
    string NameEnglish,
    string NameArabic,
    string? Description) : ICommand<JobTitleDto>;

public sealed class CreateJobTitleCommandValidator : AbstractValidator<CreateJobTitleCommand>
{
    public CreateJobTitleCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
        RuleFor(x => x.NameEnglish).NotEmpty().MaximumLength(150);
        RuleFor(x => x.NameArabic).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}

public sealed class CreateJobTitleCommandHandler : ICommandHandler<CreateJobTitleCommand, JobTitleDto>
{
    private readonly IJobTitleRepository _jobTitleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateJobTitleCommandHandler(IJobTitleRepository jobTitleRepository, IUnitOfWork unitOfWork)
    {
        _jobTitleRepository = jobTitleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<JobTitleDto> Handle(CreateJobTitleCommand request, CancellationToken cancellationToken)
    {
        if (await _jobTitleRepository.ExistsByCodeAsync(request.Code, null, cancellationToken))
        {
            throw new ConflictException($"Job title code '{request.Code}' already exists.");
        }

        var jobTitle = JobTitle.Create(
            request.Code,
            request.NameEnglish,
            request.NameArabic,
            request.Description);

        await _jobTitleRepository.AddAsync(jobTitle, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return jobTitle.ToDto();
    }
}
