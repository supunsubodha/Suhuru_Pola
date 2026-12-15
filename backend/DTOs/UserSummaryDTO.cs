namespace Backend.DTOs;

using System;

public class  UserSummaryDto
{
    public string Id { get; set; }
    public string Email { get; set; }
    public string UserName { get; set; }
    public string Role { get; set; }
    public bool IsVerified { get; set; }
    public bool Status { get; set; } //This is true if user is not suspended
    public DateTime CreatedAt { get; set; }
}