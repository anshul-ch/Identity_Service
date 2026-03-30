namespace IdentityService.API.DTOs
{
    public record ProfileResponse(
        Guid Id,
        string FullName,
        string Email,
        string PhoneNumber,
        string Role,
        bool IsActive,
        DateTime CreatedAt
    );

    public record UpdateProfileRequest(
        string FullName,
        string PhoneNumber
    );
}
