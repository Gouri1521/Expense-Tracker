using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseTracker.Models;

public class Expense
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Column(TypeName = "decimal(14,2)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "date")]
    public DateTime ExpenseDate { get; set; }

    [Required, StringLength(30)]
    public string PaymentMethod { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    [ConcurrencyCheck]
    public int Version { get; set; } = 1;

    public Category? Category { get; set; }
}
