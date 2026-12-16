namespace WebApiGetway.Models.Auth
{
    public record RegisterHttpRequest(
        string Name,
        string Surname,
        string Email,
        string Password,
        string PasswordConfirmation);

    public record LoginHttpRequest(
        string Login,
        string Password);

    public record GoogleLoginHttpRequest(
        string IdToken);

    public record LogoutHttpRequest(
        string RefreshToken);

    public record ChangePasswordHttpRequest(
        int UserId,
        string CurrentPassword,
        string NewPassword,
        string ConfirmNewPassword);

    public record AuthUserHttpResponse(
        int Id,
        string Name,
        string Surname,
        string Email,
        string Login,
        string Role);

    public record AuthHttpResponse(
        AuthUserHttpResponse? User,
        string Token,
        string RefreshToken,
        string ExpireAt);
}
