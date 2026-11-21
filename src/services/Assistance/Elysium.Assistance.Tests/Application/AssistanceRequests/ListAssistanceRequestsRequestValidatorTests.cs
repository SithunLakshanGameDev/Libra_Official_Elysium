using Elysium.Assistance.Application.AssistanceRequests.Validation;
using Elysium.Assistance.Contracts.AssistanceRequests;

namespace Elysium.Assistance.Tests.Application.AssistanceRequests;

public sealed class ListAssistanceRequestsRequestValidatorTests
{
    private readonly ListAssistanceRequestsRequestValidator _validator =
        new();

    [Fact]
    public async Task DefaultRequest_PassesValidation()
    {
        var request = new ListAssistanceRequestsRequest();

        var result = await _validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task PageNumberBelowOne_ReturnsFieldError()
    {
        var request = new ListAssistanceRequestsRequest(
            PageNumber: 0);

        var result = await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == "PageNumber");
    }

    [Fact]
    public async Task PageSizeAboveOneHundred_ReturnsFieldError()
    {
        var request = new ListAssistanceRequestsRequest(
            PageSize: 101);

        var result = await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == "PageSize");
    }

    [Fact]
    public async Task EmptyCrisisId_ReturnsFieldError()
    {
        var request = new ListAssistanceRequestsRequest(
            CrisisId: Guid.Empty);

        var result = await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error => error.PropertyName == "CrisisId");
    }
}