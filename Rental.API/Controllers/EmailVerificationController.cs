using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Rental.API.Services;
using System.Security.Claims;

namespace Rental.API.Controllers
{
    [Route("api/emailverification")]
    [ApiController]
    public class EmailVerificationController : ControllerBase
    {
        private readonly IEmailVerificationService emailVerificationService;
        public EmailVerificationController(IEmailVerificationService emailVerificationService)
        {
            this.emailVerificationService = emailVerificationService;
        }

        [Authorize]
        [HttpPost("resend")]
        public async Task<IActionResult> ResendVerification()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await emailVerificationService.ResendVerificationAsync(userId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Ok("Successfully resend the email verification.");
        }

        [HttpPost("verify/{token}")]
        public async Task<IActionResult> Verify(string token)
        {
            var result = await emailVerificationService.VerifyAsync(token);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Ok("Successfully verify the email verification.");
        }

    }
}
