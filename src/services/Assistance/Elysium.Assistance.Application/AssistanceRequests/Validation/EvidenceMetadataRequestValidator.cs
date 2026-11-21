using Elysium.Assistance.Contracts.AssistanceRequests;
using FluentValidation;

namespace Elysium.Assistance.Application.AssistanceRequests.Validation;

public sealed class EvidenceMetadataRequestValidator
    : AbstractValidator<EvidenceMetadataRequest>
{
    private const long MaximumFileSizeBytes =
        10 * 1024 * 1024;

    private static readonly HashSet<string> AllowedContentTypes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "image/jpeg",
            "image/png",
            "application/pdf"
        };

    public EvidenceMetadataRequestValidator()
    {
        RuleFor(evidence => evidence.FileName)
            .NotEmpty()
            .WithMessage("Evidence file name is required.")
            .MaximumLength(255)
            .WithMessage(
                "Evidence file name must not exceed 255 characters.")
            .Must(BeFileNameOnly)
            .WithMessage(
                "Evidence file name must not contain a directory path.");

        RuleFor(evidence => evidence.ContentType)
            .NotEmpty()
            .WithMessage("Evidence content type is required.")
            .Must(BeAllowedContentType)
            .WithMessage(
                "Evidence content type must be JPEG, PNG or PDF.");

        RuleFor(evidence => evidence.FileSizeBytes)
            .GreaterThan(0)
            .WithMessage(
                "Evidence file size must be greater than zero.")
            .LessThanOrEqualTo(MaximumFileSizeBytes)
            .WithMessage(
                "Evidence file size must not exceed 10 MB.");

        RuleFor(evidence => evidence.StorageReference)
            .NotEmpty()
            .WithMessage("Evidence storage reference is required.")
            .MaximumLength(500)
            .WithMessage(
                "Evidence storage reference must not exceed 500 characters.");

        RuleFor(evidence => evidence.Description)
            .MaximumLength(500)
            .When(evidence =>
                !string.IsNullOrWhiteSpace(evidence.Description))
            .WithMessage(
                "Evidence description must not exceed 500 characters.");
    }

    private static bool BeAllowedContentType(string contentType)
    {
        return !string.IsNullOrWhiteSpace(contentType)
            && AllowedContentTypes.Contains(contentType);
    }

    private static bool BeFileNameOnly(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return true;
        }

        return string.Equals(
            Path.GetFileName(fileName),
            fileName,
            StringComparison.Ordinal);
    }
}