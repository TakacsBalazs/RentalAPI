namespace Rental.API.Models
{
    public class EmailVerification
    {
        public string Token { get; set; }

        public string UserId { get; set; } = string.Empty;

        public User User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime ExpiresAt { get; set; }

        public DateTime? UsedAt { get; set; }
    }
}
