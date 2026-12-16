using AuthService.Protos;
using MediatR;
using WebApiGetway.Models.Auth;

namespace WebApiGetway.MediatR.Auth.Login
{
    public record LoginCommand(LoginHttpRequest Request) : IRequest<LoginReply>;

    public class LoginHandler : IRequestHandler<LoginCommand, LoginReply>
    {
        private readonly AuthService.Protos.Auth.AuthClient _authClient;

        public LoginHandler(AuthService.Protos.Auth.AuthClient authClient)
        {
            _authClient = authClient;
        }

        public async Task<LoginReply> Handle(LoginCommand command, CancellationToken cancellationToken)
        {
            var req = command.Request;
            return await _authClient.LoginAsync(new LoginRequest
            {
                Login = req.Login ?? string.Empty,
                Password = req.Password ?? string.Empty
            }, cancellationToken: cancellationToken);
        }
    }
}
