using Elysium.Assistance.Application.AssistanceRequests.Validation;
using Elysium.Assistance.Contracts.AssistanceRequests;

namespace Elysium.Assistance.Tests.Application.AssistanceRequests;

public sealed class SubmitAssistanceRequestRequestValidatorTests
{
    private readonly SubmitAssistanceRequestRequestValidator _validator =
        new();

    [Fact]
    public async Task ValidRequest_PassesValidation()
    {
        var request = CreateValidRequest();

        var result = await _validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task EmptyCrisisId_ReturnsFieldError()
    {
        var request = CreateValidRequest() with
        {
            CrisisId = Guid.Empty
        };

        var result = await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == "CrisisId");
    }

    [Fact]
    public async Task ZeroPeopleAffected_ReturnsFieldError()
    {
        var request = CreateValidRequest() with
        {
            PeopleAffected = 0
        };

        var result = await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == "PeopleAffected");
    }

    [Fact]
    public async Task ShortDescription_ReturnsFieldError()
    {
        var request = CreateValidRequest() with
        {
            Description = "Too short"
        };

        var result = await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == "Description");
    }

    private static SubmitAssistanceRequestRequest CreateValidRequest()
    {
        return new SubmitAssistanceRequestRequest(
            Guid.NewGuid(),
            null,
            "Medical",
            "Urgent medicine is required for affected residents.",
            4,
            []);
    }
}