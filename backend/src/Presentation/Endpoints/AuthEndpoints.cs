using Application.Commons.Constants;
using Application.Commons.Interfaces.Auth;
using Application.Commons.Result;
using Application.Dto.Auth;
using Application.Features.User.Commands.Create;
using Carter.OpenApi;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Presentation.Extensions;

namespace Presentation.Endpoints;

public class AuthEndpoints() : ApiModule($"/{EndpointTag.ToLower()}")
{
    private const string EndpointTag = "Auth";
    
    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        // POST
        app.MapPost("/login", async ([FromBody] LoginDto login, [FromServices] IAuthService authService) =>
                await authService.LoginAsync(login.Identifier, login.Password))
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("anonymous-auth");
        app.MapPost("/logout", async ([FromBody] LogoutRequestDto logout, [FromServices] IAuthService authService) =>
                await authService.LogoutAsync(logout.RefreshToken))
            .IncludeInOpenApi()
            .RequireAuthorization()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        app.MapPost("/register", async ([FromBody] RegisterDto register, [FromServices] IAuthService authService) =>
                await authService.RegisterAsync(register))
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("anonymous-auth");
        app.MapPost("/refresh", async ([FromBody] RefreshTokenDto refreshRequest, [FromServices] IAuthService authService) => 
                await authService.RefreshTokenAsync(refreshRequest.RefreshToken))
            .IncludeInOpenApi()
            .RequireAuthorization()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        app.MapPost("/delete", async ([FromServices] IAuthService authService, DeleteUserDto deleteUser) =>
                await authService.DeleteMyUserAsync(deleteUser.Password))
            .IncludeInOpenApi()
            .RequireAuthorization()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        app.MapPost("/upload-profile-picture", async ([FromServices] ISender sender, [FromForm] IFormFile file) => 
                await sender.Send(new UploadUserProfilePictureCommand(file)))
            .DisableAntiforgery()
            .IncludeInOpenApi()
            .RequireAuthorization()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        
        // PATCH
        app.MapPatch("/update", async ([FromBody] UpdateUserDto updateUser, [FromServices] IAuthService authService) =>
                await authService.UpdateUserAsync(updateUser.NewFirstName, updateUser.NewLastName, updateUser.NewUsername,
                    updateUser.OldPassword, updateUser.NewPassword, updateUser.ConfirmPassword, updateUser.Language))
            .IncludeInOpenApi()
            .RequireAuthorization()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
    }
}