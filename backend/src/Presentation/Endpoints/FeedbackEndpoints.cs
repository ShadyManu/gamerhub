using Application.Dto.Feedback;
using Application.Features.Feedback.Commands.Create;
using Carter.OpenApi;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Presentation.Extensions;

namespace Presentation.Endpoints;

public class FeedbackEndpoints() : ApiModule("/feedback")
{
    private const string EndpointTag = "Feedback";

    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        // POST
        app.MapPost("/", async (ISender sender, CreateFeedbackDto createFeedback) =>
                await sender.Send(new CreateFeedbackCommand(createFeedback.Title, createFeedback.Message)))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
    }
}