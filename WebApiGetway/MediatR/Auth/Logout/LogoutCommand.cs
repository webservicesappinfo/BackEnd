using AuthService.Protos;
using MediatR;

namespace WebApiGetway.MediatR.Auth.Logout
{
    public record LogoutCommand(string RefreshToken) : IRequest<LogoutReply>;

    public class LogoutHandler : IRequestHandler<LogoutCommand, LogoutReply>
    {
        private readonly AuthService.Protos.Auth.AuthClient _authClient;

        public LogoutHandler(AuthService.Protos.Auth.AuthClient authClient)
        {
            _authClient = authClient;
        }

        public async Task<LogoutReply> Handle(LogoutCommand command, CancellationToken cancellationToken)
        {
            return await _authClient.LogoutAsync(new LogoutRequest
            {
                RefreshToken = command.RefreshToken ?? string.Empty
            }, cancellationToken: cancellationToken);
        }
    }
}
