using System.ComponentModel.DataAnnotations;

public class CreateAccountDto
{
    [Required]
    public string Owner { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Balance must be non-negative.")]
    public decimal Balance { get; set; }
}