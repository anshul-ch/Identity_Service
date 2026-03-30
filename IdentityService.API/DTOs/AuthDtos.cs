namespace IdentityService.API.DTOs
{
    public record SignupRequest(
        string FullName,
        string Email,
        string PhoneNumber,
        string Password
    );

    public record LoginRequest(
        string Email,
        string Password
    );

    public record RefreshRequest(string RefreshToken);
    public record LogoutRequest(string RefreshToken);

    public record AuthResponse(
        string AccessToken,
        string RefreshToken,
        string Email,
        string Role
    );
}
