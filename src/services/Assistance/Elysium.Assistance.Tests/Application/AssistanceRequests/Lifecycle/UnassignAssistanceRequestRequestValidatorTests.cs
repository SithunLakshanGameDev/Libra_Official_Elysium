using Elysium.Assistance.Application.AssistanceRequests
    .Lifecycle.Validation;
using Elysium.Assistance.Contracts.AssistanceRequests
    .Lifecycle;

namespace Elysium.Assistance.Tests.Application
    .AssistanceRequests.Lifecycle;

public sealed class
    UnassignAssistanceRequestRequestValidatorTests
{
    private const string ValidRowVersion =
        "AAAAAAAAAAE=";

    private readonly
        UnassignAssistanceRequestRequestValidator _validator =
            new();

    [Fact]
    public async Task ValidRequest_PassesValidation()
    {
        var request =
            new UnassignAssistanceRequestRequest(
                "Coordinator is no longer available.",
                ValidRowVersion);

        var result =
            await _validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task EmptyReason_ReturnsFieldError()
    {
        var request =
            new UnassignAssistanceRequestRequest(
                string.Empty,
                ValidRowVersion);

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.Reason));
    }

    [Fact]
    public async Task ReasonAboveLimit_ReturnsFieldError()
    {
        var request =
            new UnassignAssistanceRequestRequest(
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

    [Fact]
    public async Task InvalidRowVersion_ReturnsFieldError()
    {
        var request =
            new UnassignAssistanceRequestRequest(
                "Coordinator is unavailable.",
                "invalid");

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.RowVersion));
    }
}