using System.Security.Claims;
using IdentityService.API.DTOs;
using IdentityService.Domain.Entities;
using IdentityService.Domain.Enums;
using IdentityService.Domain.Interfaces;
using IdentityService.Infrastructure.Publishers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IdentityService.API.Controllers
{

    [ApiController]
    [Route("api/kyc")]
    [Authorize]
    public class KycController : ControllerBase
    {
        private readonly IKycRepository _kyc;
        private readonly IUserRepository _users;
        private readonly KycEventPublisher _publisher;

        public KycController(IKycRepository kyc, IUserRepository users, KycEventPublisher publisher)
        {
            _kyc = kyc;
            _users = users;
            _publisher = publisher;
        }

        [HttpPost("submit")]
        public async Task<IActionResult> Submit([FromBody] KycSubmitRequest req)
        {
            var userId = Guid.Parse(User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException("User ID claim missing."));

            var submission = new KycSubmission
            {
                UserId = userId,
                DocumentType = req.DocumentType,
                DocumentUrl = req.DocumentUrl
            };

            await _kyc.AddAsync(submission);
            return Ok(new { message = "KYC submitted successfully.", id = submission.Id });
        }

        [HttpGet("status")]
        public async Task<IActionResult> Status()
        {
            var userId = Guid.Parse(User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException("User ID claim missing."));
            var latest = await _kyc.GetLatestByUserIdAsync(userId);
            if (latest is null)
            {
                return NotFound(new { message = "No KYC submission found." });
            }

            return Ok(new KycStatusResponse(latest.Id, latest.DocumentType,
                latest.Status.ToString(), latest.RejectionReason, latest.SubmittedAt, latest.ReviewedAt));
        }

        [HttpGet("admin/pending")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Pending()
        {
            var list = await _kyc.GetByStatusAsync(KycStatus.Pending);
            return Ok(list.Select(k => new KycStatusResponse(k.Id, k.DocumentType,
                k.Status.ToString(), k.RejectionReason, k.SubmittedAt, k.ReviewedAt)));
        }

        [HttpPost("admin/{id}/approve")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(Guid id)
        {
            var submission = await _kyc.GetByIdAsync(id);
            if (submission is null)
            {
                return NotFound();
            }

            var adminId = Guid.Parse(User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException("admin ID claim missing."));
            submission.Status = KycStatus.Approved;
            submission.ReviewedByAdminId = adminId;
            submission.ReviewedAt = DateTime.UtcNow;
            await _kyc.UpdateAsync(submission);

            await _publisher.PublishKycStatusChangedAsync(submission.UserId, submission.User.Email, "Approved", null);

            return Ok(new { message = "KYC approved." });
        }

        [HttpPost("admin/{id}/reject")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reject(Guid id, [FromBody] KycReviewRequest req)
        {
            var submission = await _kyc.GetByIdAsync(id);
            if (submission is null)
            {
                return NotFound();
            }

            var adminId = Guid.Parse(User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException("admin ID claim missing."));
            submission.Status = KycStatus.Rejected;
            submission.ReviewedByAdminId = adminId;
            submission.ReviewedAt = DateTime.UtcNow;
            submission.RejectionReason = req.RejectionReason;
            await _kyc.UpdateAsync(submission);

            await _publisher.PublishKycStatusChangedAsync(submission.UserId, submission.User.Email, "Rejected", req.RejectionReason);

            return Ok(new { message = "KYC rejected." });
        }
    }
}