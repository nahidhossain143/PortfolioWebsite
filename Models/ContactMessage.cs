using System.ComponentModel.DataAnnotations;

namespace PortfolioWebsite.Models
{
    public class ContactMessage
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, StringLength(2000)]
        public string Message { get; set; } = "";

        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
