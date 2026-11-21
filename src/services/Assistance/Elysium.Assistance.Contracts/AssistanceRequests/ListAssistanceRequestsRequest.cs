namespace Elysium.Assistance.Contracts.AssistanceRequests;

public sealed record ListAssistanceRequestsRequest(
    int PageNumber = 1,
    int PageSize = 20,
    string? Status = null,
    Guid? CrisisId = null,
    string? RequestType = null);