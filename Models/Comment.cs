using System.ComponentModel.DataAnnotations;

public class Comment
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, StringLength(1000)]
    public string Message { get; set; } = "";

    public DateTime PostedAt { get; set; } = DateTime.UtcNow;
}
