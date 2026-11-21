using Elysium.Assistance.Application.AssistanceRequests
    .Escalations.Validation;
using Elysium.Assistance.Contracts.AssistanceRequests
    .Escalations;

namespace Elysium.Assistance.Tests.Application
    .AssistanceRequests.Escalations.Validation;

public sealed class
    ResolveAssistanceRequestEscalationRequestValidatorTests
{
    private readonly
        ResolveAssistanceRequestEscalationRequestValidator
            _validator = new();

    [Fact]
    public async Task ValidResolution_PassesValidation()
    {
        var request =
            new ResolveAssistanceRequestEscalationRequest(
                "Additional resources were assigned.");

        var result =
            await _validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptyResolution_ReturnsFieldError(
        string resolution)
    {
        var request =
            new ResolveAssistanceRequestEscalationRequest(
                resolution);

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.Resolution));
    }

    [Fact]
    public async Task ResolutionAtLimit_PassesValidation()
    {
        var request =
            new ResolveAssistanceRequestEscalationRequest(
                new string('R', 1000));

        var result =
            await _validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ResolutionAboveLimit_ReturnsFieldError()
    {
        var request =
            new ResolveAssistanceRequestEscalationRequest(
                new string('R', 1001));

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.Resolution));
    }
}