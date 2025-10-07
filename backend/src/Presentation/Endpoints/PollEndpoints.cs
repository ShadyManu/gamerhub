using Application.Dto.Hub.Polls;
using Application.Features.Hub.Polls.Commands;
using Carter.OpenApi;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Presentation.Extensions;

namespace Presentation.Endpoints;

public class PollEndpoints() : ApiModule("/poll")
{
    private const string EndpointTag = "Poll";

    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        // POST
        app.MapPost("/", async (ISender sender, CreatePollDto createPoll) =>
                await sender.Send(new CreatePollCommand(
                    createPoll.SessionId,
                    createPoll.Question,
                    createPoll.CanUsersVoteMultipleOptions,
                    createPoll.DurationInHours,
                    createPoll.Options)))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        
        // PATCH
        app.MapPatch("/", async (ISender sender, AnswerPollDto answerPoll) =>
                await sender.Send(new AnswerPollCommand(answerPoll.PollId, answerPoll.PollOptionIds)))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
    }
}