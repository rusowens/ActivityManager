using System.ComponentModel.DataAnnotations;

namespace ActivityManager.Models;

public class Activity
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    public int? CategoryId { get; set; }
    public int? ProgressId { get; set; }
    public int? PriorityId { get; set; }

    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    public int? ImoContact { get; set; }

    [StringLength(4000)]
    public string? Notes { get; set; }

    public int? ImoArea { get; set; }
    public int? ItemType { get; set; }

    [StringLength(300)]
    public string? Path { get; set; }
}
