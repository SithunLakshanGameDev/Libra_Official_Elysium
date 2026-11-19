using Elysium.Assistance.Application.AssistanceRequests
    .Escalations.Validation;
using Elysium.Assistance.Contracts.AssistanceRequests
    .Escalations;

namespace Elysium.Assistance.Tests.Application
    .AssistanceRequests.Escalations.Validation;

public sealed class
    CreateAssistanceRequestEscalationRequestValidatorTests
{
    private readonly
        CreateAssistanceRequestEscalationRequestValidator
            _validator = new();

    [Theory]
    [InlineData("High")]
    [InlineData("Critical")]
    [InlineData("high")]
    [InlineData("critical")]
    public async Task ValidPriority_PassesValidation(
        string priority)
    {
        var request =
            new CreateAssistanceRequestEscalationRequest(
                priority,
                "The request requires supervisory review.");

        var result =
            await _validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Normal")]
    [InlineData("Low")]
    [InlineData("Urgent")]
    [InlineData("999")]
    public async Task InvalidPriority_ReturnsFieldError(
        string priority)
    {
        var request =
            new CreateAssistanceRequestEscalationRequest(
                priority,
                "The request requires supervisory review.");

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.Priority));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptyReason_ReturnsFieldError(
        string reason)
    {
        var request =
            new CreateAssistanceRequestEscalationRequest(
                "High",
                reason);

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.Reason));
    }

    [Fact]
    public async Task ReasonAtLimit_PassesValidation()
    {
        var request =
            new CreateAssistanceRequestEscalationRequest(
                "Critical",
                new string('R', 1000));

        var result =
            await _validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ReasonAboveLimit_ReturnsFieldError()
    {
        var request =
            new CreateAssistanceRequestEscalationRequest(
                "Critical",
                new string('R', 1001));

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.Reason));
    }
}