using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rental.API.Common;
using Rental.API.Data;
using Rental.API.Models;
using Rental.API.Services.Email;

namespace Rental.API.Services
{
    public class EmailVerificationService : IEmailVerificationService
    {
        private readonly AppDbContext context;
        private readonly IEmailSender emailSender;

        private readonly UserManager<User> userManager;

        public EmailVerificationService(AppDbContext context, IEmailSender emailSender, UserManager<User> userManager)
        {
            this.context = context;
            this.emailSender = emailSender;
            this.userManager = userManager;
        }

        public async Task<Result> SendVerificationAsync(string userId)
        {
            var user = await context.Users.FindAsync(userId);
            if (user == null)
            {
                return Result.Failure("User not found!");
            }

            if (user.EmailConfirmed)
            {
                return Result.Failure("Email is verified!");
            }
            
            string token = Guid.NewGuid().ToString();

            var EmailVerification = new EmailVerification
            {
                Token = token,
                UserId = userId,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
            };

            context.EmailVerifications.Add(EmailVerification);
            await context.SaveChangesAsync();

            await emailSender.SendAsync(user.Email, "Email megerősítése", $"A megerősítő kódod (token): {token}");

            return Result.Success();
        }

        public async Task<Result> ResendVerificationAsync(string userId)
        {
            var user = await context.Users.FindAsync(userId);
            if (user == null)
            {
                return Result.Failure("User not found!");
            }

            if (user.EmailConfirmed)
            {
                return Result.Failure("Email is verified!");
            }

            var lastVerification = await context.EmailVerifications.Where(x => x.UserId == userId).OrderByDescending(x => x.CreatedAt).FirstOrDefaultAsync();
            if (lastVerification != null && DateTime.UtcNow - lastVerification.CreatedAt < TimeSpan.FromMinutes(2)) {
                return Result.Failure("Plesae wait 2 minutes before resending another verification email.");
            }

            var unusedTokens = await context.EmailVerifications.Where(x => x.UserId == userId && x.UsedAt == null && x.ExpiresAt > DateTime.UtcNow).ExecuteUpdateAsync(s => s.SetProperty(x => x.ExpiresAt, DateTime.UtcNow));

            return await SendVerificationAsync(userId);
        }

        public async Task<Result> VerifyAsync(string token)
        {
            var verification = await context.EmailVerifications.FindAsync(token);
            if(verification == null)
            {
                return Result.Failure("Invalid Token!");
            }

            if(verification.UsedAt != null)
            {
                return Result.Failure("Token is used!");
            }

            if (verification.ExpiresAt <= DateTime.UtcNow) 
            {
                return Result.Failure("Token is expired!");
            }

            var user = await userManager.FindByIdAsync(verification.UserId);
            if (user == null)
            {
                return Result.Failure("User not found!");
            }

            if (!user.EmailConfirmed)
            {
                user.EmailConfirmed = true;
                var updateResult = await userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    var errors = updateResult.Errors.Select(e => e.Description).ToList();
                    return Result.Failure(errors);
                }
            }

            verification.UsedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();

            return Result.Success();
        }
    }
}
