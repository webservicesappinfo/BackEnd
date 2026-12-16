using AuthService.Protos;
using MediatR;
using WebApiGetway.Models.Auth;

namespace WebApiGetway.MediatR.Auth.GoogleLogin
{
    public record GoogleLoginCommand(GoogleLoginHttpRequest Request) : IRequest<GoogleLoginReply>;

    public class GoogleLoginHandler : IRequestHandler<GoogleLoginCommand, GoogleLoginReply>
    {
        private readonly AuthService.Protos.Auth.AuthClient _authClient;

        public GoogleLoginHandler(AuthService.Protos.Auth.AuthClient authClient)
        {
            _authClient = authClient;
        }

        public async Task<GoogleLoginReply> Handle(GoogleLoginCommand command, CancellationToken cancellationToken)
        {
            return await _authClient.GoogleLoginAsync(new GoogleLoginRequest
            {
                IdToken = command.Request.IdToken ?? string.Empty
            }, cancellationToken: cancellationToken);
        }
    }
}
