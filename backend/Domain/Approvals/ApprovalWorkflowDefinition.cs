using SMIT.HR.Domain.Common;

namespace SMIT.HR.Domain.Approvals;

public sealed class ApprovalWorkflowDefinition : AuditableEntity
{
    private readonly List<ApprovalWorkflowStepDefinition> _steps = [];

    private ApprovalWorkflowDefinition()
    {
    }

    private ApprovalWorkflowDefinition(
        string code,
        string nameEnglish,
        string nameArabic,
        string? description,
        bool requiresApproval)
    {
        Code = NormalizeCode(code);
        NameEnglish = NormalizeDisplayValue(nameEnglish);
        NameArabic = NormalizeDisplayValue(nameArabic);
        Description = NormalizeOptionalDisplayValue(description);
        RequiresApproval = requiresApproval;
        IsActive = true;
    }

    public string Code { get; private set; } = string.Empty;

    public string NameEnglish { get; private set; } = string.Empty;

    public string NameArabic { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public bool RequiresApproval { get; private set; }

    public bool IsActive { get; private set; }

    public IReadOnlyCollection<ApprovalWorkflowStepDefinition> Steps => _steps.AsReadOnly();

    public static ApprovalWorkflowDefinition Create(
        string code,
        string nameEnglish,
        string nameArabic,
        string? description,
        bool requiresApproval)
    {
        return new ApprovalWorkflowDefinition(code, nameEnglish, nameArabic, description, requiresApproval);
    }

    public void UpdateDetails(
        string code,
        string nameEnglish,
        string nameArabic,
        string? description,
        bool requiresApproval)
    {
        Code = NormalizeCode(code);
        NameEnglish = NormalizeDisplayValue(nameEnglish);
        NameArabic = NormalizeDisplayValue(nameArabic);
        Description = NormalizeOptionalDisplayValue(description);
        RequiresApproval = requiresApproval;

        ValidateSteps(requiresApproval, _steps);
    }

    public void ReplaceSteps(IEnumerable<ApprovalWorkflowStepDefinition> steps)
    {
        var orderedSteps = steps
            .OrderBy(step => step.StepOrder)
            .ToList();

        ValidateSteps(RequiresApproval, orderedSteps);

        _steps.Clear();
        _steps.AddRange(orderedSteps);
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    private static void ValidateSteps(
        bool requiresApproval,
        IReadOnlyCollection<ApprovalWorkflowStepDefinition> steps)
    {
        if (requiresApproval && steps.Count == 0)
        {
            throw new InvalidOperationException("Approval workflow requires at least one approval step.");
        }

        var duplicateOrder = steps
            .GroupBy(step => step.StepOrder)
            .FirstOrDefault(group => group.Count() > 1);

        if (duplicateOrder is not null)
        {
            throw new InvalidOperationException("Approval step order values must be unique.");
        }
    }

    private static string NormalizeCode(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Code is required.", nameof(value));
        }

        return value.Trim().ToUpperInvariant();
    }

    private static string NormalizeDisplayValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", nameof(value));
        }

        return value.Trim();
    }

    private static string? NormalizeOptionalDisplayValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
