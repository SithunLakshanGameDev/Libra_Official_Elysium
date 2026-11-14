using Elysium.Intelligence.Application.Recommendations;

namespace Elysium.Intelligence.Api.Recommendations;

public static class RecommendationEndpoints
{
    public static IEndpointRouteBuilder MapRecommendationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/recommendations")
            .WithTags("Recommendations");

        group.MapPost("/", Create)
            .WithName("CreateRecommendation")
            .Produces<RecommendationResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapGet("/{id:guid}", Get)
            .WithName("GetRecommendation")
            .Produces<RecommendationResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> Create(
        CreateRecommendationRequest? request,
        AdvisoryRecommendationService recommendations,
        HttpContext http,
        CancellationToken cancellationToken)
    {
        if (request is null)
        {
            return RecommendationProblems.Validation(http, "request", "Request body is required.");
        }

        try
        {
            var advisory = await recommendations.CreateAsync(
                new RecommendationRequest(
                    request.SubjectId,
                    request.SubjectType ?? string.Empty,
                    request.Kind,
                    request.Urgency,
                    request.PeopleAffected,
                    request.CoverageRatio),
                request.ActorId,
                http.Items["CorrelationId"] as string,
                cancellationToken);

            var response = RecommendationResponse.From(advisory.Recommendation);
            return Results.Created($"/api/v1/recommendations/{response.Id}", response);
        }
        catch (ArgumentException exception)
        {
            return RecommendationProblems.FromArgument(http, exception);
        }
    }

    private static async Task<IResult> Get(
        Guid id,
        AdvisoryRecommendationService recommendations,
        HttpContext http,
        CancellationToken cancellationToken)
    {
        try
        {
            var recommendation = await recommendations.GetAsync(id, cancellationToken);
            if (recommendation is null)
            {
                return RecommendationProblems.NotFound(http);
            }

            return Results.Ok(RecommendationResponse.From(recommendation));
        }
        catch (ArgumentException exception)
        {
            return RecommendationProblems.FromArgument(http, exception);
        }
    }
}
