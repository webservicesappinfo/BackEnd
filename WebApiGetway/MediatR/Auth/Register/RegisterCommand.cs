using AuthService.Protos;
using MediatR;
using WebApiGetway.Models.Auth;

namespace WebApiGetway.MediatR.Auth.Register
{
    public record RegisterCommand(RegisterHttpRequest Request) : IRequest<RegisterReply>;

    public class RegisterHandler : IRequestHandler<RegisterCommand, RegisterReply>
    {
        private readonly AuthService.Protos.Auth.AuthClient _authClient;

        public RegisterHandler(AuthService.Protos.Auth.AuthClient authClient)
        {
            _authClient = authClient;
        }

        public async Task<RegisterReply> Handle(RegisterCommand command, CancellationToken cancellationToken)
        {
            var req = command.Request;
            return await _authClient.RegisterAsync(new RegisterRequest
            {
                Name = req.Name ?? string.Empty,
                Surname = req.Surname ?? string.Empty,
                Email = req.Email ?? string.Empty,
                Password = req.Password ?? string.Empty,
                PasswordConfirmation = req.PasswordConfirmation ?? string.Empty
            }, cancellationToken: cancellationToken);
        }
    }
}
