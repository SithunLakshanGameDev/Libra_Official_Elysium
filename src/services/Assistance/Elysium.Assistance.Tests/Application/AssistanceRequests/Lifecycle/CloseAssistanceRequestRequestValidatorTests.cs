using Elysium.Assistance.Application.AssistanceRequests
    .Lifecycle.Validation;
using Elysium.Assistance.Contracts.AssistanceRequests
    .Lifecycle;

namespace Elysium.Assistance.Tests.Application
    .AssistanceRequests.Lifecycle;

public sealed class
    CloseAssistanceRequestRequestValidatorTests
{
    private const string ValidRowVersion =
        "AAAAAAAAAAE=";

    private readonly
        CloseAssistanceRequestRequestValidator _validator =
            new();

    [Fact]
    public async Task ValidRequest_PassesValidation()
    {
        var request =
            new CloseAssistanceRequestRequest(
                "Assistance delivery was verified.",
                ValidRowVersion);

        var result =
            await _validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task EmptyClosureReason_ReturnsFieldError()
    {
        var request =
            new CloseAssistanceRequestRequest(
                string.Empty,
                ValidRowVersion);

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.ClosureReason));
    }

    [Fact]
    public async Task ClosureReasonAboveLimit_ReturnsFieldError()
    {
        var request =
            new CloseAssistanceRequestRequest(
                new string('R', 1001),
                ValidRowVersion);

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.ClosureReason));
    }

    [Fact]
    public async Task InvalidRowVersion_ReturnsFieldError()
    {
        var request =
            new CloseAssistanceRequestRequest(
                "Assistance delivery was verified.",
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