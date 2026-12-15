namespace Backend.Models;

using System.ComponentModel.DataAnnotations;

public class Complain
{
    public int ComplainId { get; set; }

    public string ComplainerId { get; set; } = string.Empty;
    public User Complainer { get; set; }

    public string RespondentId { get; set; } = string.Empty;
    public User? Respondent { get; set; }

    public int? ProductId { get; set; }
    public Product? Product { get; set; }

    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;
    public bool IsResolved { get; set; } = false;
}