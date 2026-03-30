namespace IdentityService.API.DTOs
{
    public record KycSubmitRequest(
        string DocumentType,
        string DocumentUrl
    );

    public record KycReviewRequest(string? RejectionReason);

    public record KycStatusResponse(
        Guid Id,
        string DocumentType,
        string Status,
        string? RejectionReason,
        DateTime SubmittedAt,
        DateTime? ReviewedAt
    );
}
