using Elysium.Assistance.Application.AssistanceRequests
    .Lifecycle.Validation;
using Elysium.Assistance.Contracts.AssistanceRequests
    .Lifecycle;

namespace Elysium.Assistance.Tests.Application
    .AssistanceRequests.Lifecycle;

public sealed class
    AssignAssistanceRequestRequestValidatorTests
{
    private const string ValidRowVersion =
        "AAAAAAAAAAE=";

    private readonly
        AssignAssistanceRequestRequestValidator _validator =
            new();

    [Fact]
    public async Task ValidRequest_PassesValidation()
    {
        var request = new AssignAssistanceRequestRequest(
            Guid.NewGuid(),
            "Assigned to emergency coordinator.",
            ValidRowVersion);

        var result =
            await _validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task EmptyCoordinatorId_ReturnsFieldError()
    {
        var request = new AssignAssistanceRequestRequest(
            Guid.Empty,
            null,
            ValidRowVersion);

        var result =
            await _validator.ValidateAsync(request);

        Assert.Contains(
            result.Errors,
            error =>
                error.PropertyName ==
                nameof(request.CoordinatorUserId));
    }

    [Fact]
    public async Task InvalidRowVersion_ReturnsFieldError()
    {
        var request = new AssignAssistanceRequestRequest(
            Guid.NewGuid(),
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
        var request = new AssignAssistanceRequestRequest(
            Guid.NewGuid(),
            new string('A', 501),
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