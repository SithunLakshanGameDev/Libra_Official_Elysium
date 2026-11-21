using Elysium.Assistance.Application.AssistanceRequests
    .Lifecycle.Validation;
using Elysium.Assistance.Contracts.AssistanceRequests
    .Lifecycle;

namespace Elysium.Assistance.Tests.Application
    .AssistanceRequests.Lifecycle;

public sealed class
    TransitionAssistanceRequestRequestValidatorTests
{
    private const string ValidRowVersion =
        "AAAAAAAAAAE=";

    private readonly
        TransitionAssistanceRequestRequestValidator _validator =
            new();

    [Fact]
    public async Task ValidRequest_PassesValidation()
    {
        var request =
            new TransitionAssistanceRequestRequest(
                "UnderReview",
                null,
                ValidRowVersion);

        var result =
            await _validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task UnknownStatus_ReturnsFieldError()
    {
        var request =
            new TransitionAssistanceRequestRequest(
                "UnknownStatus",
                null,
                ValidRowVersion);

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.TargetStatus));
    }

    [Fact]
    public async Task EmptyStatus_ReturnsFieldError()
    {
        var request =
            new TransitionAssistanceRequestRequest(
                string.Empty,
                null,
                ValidRowVersion);

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.TargetStatus));
    }

    [Fact]
    public async Task InvalidRowVersion_ReturnsFieldError()
    {
        var request =
            new TransitionAssistanceRequestRequest(
                "UnderReview",
                null,
                "not-base64");

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.RowVersion));
    }

    [Fact]
    public async Task ReasonAboveLimit_ReturnsFieldError()
    {
        var request =
            new TransitionAssistanceRequestRequest(
                "UnderReview",
                new string('R', 1001),
                ValidRowVersion);

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.Reason));
    }
}