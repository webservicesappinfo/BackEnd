using AuthService.Protos;
using Grpc.Core;
using WebApiGetway.Protos;

namespace WebApiGetway.Services
{
    public class WebApiServiceImp : WebApi.WebApiBase
    {
        private readonly Auth.AuthClient _authClient;

        public WebApiServiceImp(Auth.AuthClient authClient)
        {
            _authClient = authClient;
        }

        #region AuthService
        public override async Task<RegisterReply> ApiRegister(RegisterRequest request, ServerCallContext context)
        {
            return await _authClient.RegisterAsync(request, cancellationToken: context.CancellationToken);
        }

        public override async Task<LoginReply> ApiLogin(LoginRequest request, ServerCallContext context)
        {
            return await _authClient.LoginAsync(request, cancellationToken: context.CancellationToken);
        }

        public override async Task<GoogleLoginReply> ApiGoogleLogin(GoogleLoginRequest request, ServerCallContext context)
        {
            return await _authClient.GoogleLoginAsync(request, cancellationToken: context.CancellationToken);
        }

        public override async Task<LogoutReply> ApiLogout(LogoutRequest request, ServerCallContext context)
        {
            return await _authClient.LogoutAsync(request, cancellationToken: context.CancellationToken);
        }

        public override async Task<ChangePasswordReply> ApiChangePassword(ChangePasswordRequest request, ServerCallContext context)
        {
            return await _authClient.ChangePasswordAsync(request, cancellationToken: context.CancellationToken);
        }
        #endregion
    }
}
