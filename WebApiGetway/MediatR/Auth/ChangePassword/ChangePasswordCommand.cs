using AuthService.Protos;
using MediatR;
using WebApiGetway.Models.Auth;

namespace WebApiGetway.MediatR.Auth.ChangePassword
{
    public record ChangePasswordCommand(ChangePasswordHttpRequest Request) : IRequest<ChangePasswordReply>;

    public class ChangePasswordHandler : IRequestHandler<ChangePasswordCommand, ChangePasswordReply>
    {
        private readonly AuthService.Protos.Auth.AuthClient _authClient;

        public ChangePasswordHandler(AuthService.Protos.Auth.AuthClient authClient)
        {
            _authClient = authClient;
        }

        public async Task<ChangePasswordReply> Handle(ChangePasswordCommand command, CancellationToken cancellationToken)
        {
            var req = command.Request;
            return await _authClient.ChangePasswordAsync(new ChangePasswordRequest
            {
                UserId = req.UserId,
                CurrentPassword = req.CurrentPassword ?? string.Empty,
                NewPassword = req.NewPassword ?? string.Empty,
                ConfirmNewPassword = req.ConfirmNewPassword ?? string.Empty
            }, cancellationToken: cancellationToken);
        }
    }
}
