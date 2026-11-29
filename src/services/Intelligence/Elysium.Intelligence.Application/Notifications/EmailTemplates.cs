namespace Elysium.Intelligence.Application.Notifications;

public static class EmailTemplates
{
    public const string RecommendationRecorded = "recommendation-recorded";
    public const string ReviewDecided = "review-decided";
    public const string WorkflowNotice = "workflow-notice";
    public const string AssignmentConfirmed = "assignment-confirmed";

    private static readonly string[] WorkflowTokens = ["priority", "decision", "subjectType"];

    private static readonly string[] AssignmentTokens =
    [
        "opportunityName",
        "reference",
        "location",
        "dateTime",
        "reportingInstructions",
        "cancelInstructions"
    ];

    public static bool IsKnown(string? templateKey)
    {
        return templateKey is RecommendationRecorded or ReviewDecided or WorkflowNotice or AssignmentConfirmed;
    }

    public static RenderedEmail Render(
        string templateKey,
        string recipient,
        IReadOnlyDictionary<string, string>? tokens)
    {
        if (templateKey == AssignmentConfirmed)
        {
            var assignmentSafe = Sanitize(tokens, AssignmentTokens);
            return new RenderedEmail(
                recipient,
                "Volunteer assignment confirmed",
                $"""
                Your assignment for {Token(assignmentSafe, "opportunityName")} ({Token(assignmentSafe, "reference")}) is confirmed.
                Location: {Token(assignmentSafe, "location")}
                Date and time: {Token(assignmentSafe, "dateTime")}
                Reporting: {Token(assignmentSafe, "reportingInstructions")}
                To cancel: {Token(assignmentSafe, "cancelInstructions")}
                """);
        }

        var safe = Sanitize(tokens, WorkflowTokens);
        return templateKey switch
        {
            RecommendationRecorded => new RenderedEmail(
                recipient,
                "A recommendation is waiting for review",
                $"A recommendation was recorded for {Token(safe, "subjectType")}. Priority: {Token(safe, "priority")}."),
            ReviewDecided => new RenderedEmail(
                recipient,
                "A recommendation was reviewed",
                $"A reviewer recorded a decision for {Token(safe, "subjectType")}. Decision: {Token(safe, "decision")}."),
            WorkflowNotice => new RenderedEmail(
                recipient,
                "An Elysium workflow update",
                $"Update for {Token(safe, "subjectType")}: {Token(safe, "decision")}."),
            _ => throw new ArgumentException("Email template is not supported.", nameof(templateKey))
        };
    }

    private static Dictionary<string, string> Sanitize(IReadOnlyDictionary<string, string>? tokens)
    {
        return Sanitize(tokens, WorkflowTokens);
    }

    private static Dictionary<string, string> Sanitize(
        IReadOnlyDictionary<string, string>? tokens,
        string[] allowed)
    {
        var safe = new Dictionary<string, string>(StringComparer.Ordinal);
        if (tokens is null)
        {
            return safe;
        }

        foreach (var name in allowed)
        {
            if (!tokens.TryGetValue(name, out var value) || string.IsNullOrWhiteSpace(value))
            {
                continue;
            }

            var cleaned = value.Replace("\r", " ", StringComparison.Ordinal)
                .Replace("\n", " ", StringComparison.Ordinal)
                .Trim();
            if (cleaned.Length > 80)
            {
                cleaned = cleaned[..80];
            }

            safe[name] = cleaned;
        }

        return safe;
    }

    private static string Token(IReadOnlyDictionary<string, string> tokens, string name)
    {
        return tokens.TryGetValue(name, out var value) ? value : "not supplied";
    }
}
