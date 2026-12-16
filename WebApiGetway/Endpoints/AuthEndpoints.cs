using AuthService.Protos;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebApiGetway.MediatR.Auth.ChangePassword;
using WebApiGetway.MediatR.Auth.GoogleLogin;
using WebApiGetway.MediatR.Auth.Login;
using WebApiGetway.MediatR.Auth.Logout;
using WebApiGetway.MediatR.Auth.Register;
using WebApiGetway.Models.Auth;

namespace WebApiGetway.Endpoints
{
    public static class AuthEndpoints
    {
        /// <summary>
        /// Maps HTTP REST auth endpoints under /auth, delegating via MediatR to Auth gRPC service.
        /// </summary>
        public static RouteGroupBuilder MapAuthEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/auth");

            group.MapPost("/register", async (
                RegisterHttpRequest request,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                var reply = await mediator.Send(new RegisterCommand(request), cancellationToken);
                return ToAuthHttpResult(reply.IsSuccess, reply.ErrorMessage, reply.User, reply.Token, reply.RefreshToken, reply.ExpireAt);
            });

            group.MapPost("/login", async (
                LoginHttpRequest request,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                var reply = await mediator.Send(new LoginCommand(request), cancellationToken);
                return ToAuthHttpResult(reply.IsSuccess, reply.ErrorMessage, reply.User, reply.Token, reply.RefreshToken, reply.ExpireAt);
            });

            group.MapPost("/google-login", async (
                GoogleLoginHttpRequest request,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                var reply = await mediator.Send(new GoogleLoginCommand(request), cancellationToken);
                return ToAuthHttpResult(reply.IsSuccess, reply.ErrorMessage, reply.User, reply.Token, reply.RefreshToken, reply.ExpireAt);
            });

            group.MapPost("/logout", async (
                HttpRequest httpRequest,
                [FromHeader(Name = "X-Refresh-Token")] string? headerRefreshToken,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                var refreshToken = headerRefreshToken;
                if (string.IsNullOrWhiteSpace(refreshToken) && httpRequest.ContentLength > 0)
                {
                    var body = await httpRequest.ReadFromJsonAsync<LogoutHttpRequest>(cancellationToken);
                    refreshToken = body?.RefreshToken;
                }

                if (string.IsNullOrWhiteSpace(refreshToken))
                {
                    return Results.BadRequest("Refresh token is required.");
                }

                var reply = await mediator.Send(new LogoutCommand(refreshToken), cancellationToken);
                return reply.IsSuccess ? Results.Ok() : Results.BadRequest(reply.ErrorMessage);
            });

            group.MapPost("/change-password", async (
                ChangePasswordHttpRequest request,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                var reply = await mediator.Send(new ChangePasswordCommand(request), cancellationToken);
                return reply.IsSuccess ? Results.Ok() : Results.BadRequest(reply.ErrorMessage);
            });

            return group;
        }

        private static IResult ToAuthHttpResult(
            bool isSuccess,
            string errorMessage,
            AuthUser? user,
            string token,
            string refreshToken,
            string expireAt)
        {
            if (!isSuccess)
            {
                return Results.BadRequest(errorMessage);
            }

            var userDto = user is null
                ? null
                : new AuthUserHttpResponse(
                    user.Id,
                    user.Name,
                    user.Surname,
                    user.Email,
                    user.Login,
                    user.Role);

            return Results.Ok(new AuthHttpResponse(userDto, token, refreshToken, expireAt));
        }
    }
}
