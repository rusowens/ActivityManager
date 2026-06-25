using System.ComponentModel.DataAnnotations;

namespace ActivityManager.Models;

public class Activity : IValidatableObject
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a description.")]
    [StringLength(2000)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Please select a category.")]
    public int? CategoryId { get; set; }

    [Required(ErrorMessage = "Please select a progress status.")]
    public int? ProgressId { get; set; }

    [Required(ErrorMessage = "Please select a priority.")]
    public int? PriorityId { get; set; }

    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    [Required(ErrorMessage = "Please select an IMO contact.")]
    public int? ImoContact { get; set; }

    [StringLength(4000)]
    public string? Notes { get; set; }

    [Required(ErrorMessage = "Please select an IMO area.")]
    public int? ImoArea { get; set; }

    [Required(ErrorMessage = "Please select an item type.")]
    public int? ItemType { get; set; }

    [StringLength(300)]
    public string? Path { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.HasValue && DueDate.HasValue && DueDate.Value.Date <= StartDate.Value.Date)
        {
            yield return new ValidationResult(
                "The due date must be after the start date.",
                new[] { nameof(DueDate) });
        }
    }
}
