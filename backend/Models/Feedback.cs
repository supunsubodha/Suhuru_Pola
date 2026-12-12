namespace Backend.Models;

public class Feedback
{
    public int FeedbackId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public User? User { get; set; }

    public int Score { get; set; }
    public string? Comment { get; set; }

    public string ReviewerId { get; set; } = string.Empty;
    public User? Reviewer { get; set; }

    public DateTime CreatedAt { get; set; }
}