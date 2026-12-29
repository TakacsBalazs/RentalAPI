using Rental.API.Common;

namespace Rental.API.Services
{
    public interface IEmailVerificationService
    {
        Task<Result> SendVerificationAsync(string userId);

        Task<Result> ResendVerificationAsync(string userId);

        Task<Result> VerifyAsync(string token);
    }
}
