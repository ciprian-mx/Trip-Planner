using System.ComponentModel.DataAnnotations;

namespace TripPlanner.Models;

public class Activity : IValidatableObject
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Titlul este obligatoriu")]
    [StringLength(120, ErrorMessage = "Titlul nu poate avea mai mult de 120 de caractere")]
    [Display(Name = "Titlu")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Descrierea nu poate avea mai mult de 1000 de caractere")]
    [Display(Name = "Descriere")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Statusul este obligatoriu")]
    [Display(Name = "Status")]
    public ActivityStatus Status { get; set; } = ActivityStatus.ToDo;

    [Required(ErrorMessage = "Data de început este obligatorie")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Data de început")]
    public DateTime? StartDate { get; set; }

    [Required(ErrorMessage = "Data de sfârșit este obligatorie")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Data de sfârșit")]
    public DateTime? EndDate { get; set; }

    [Required]
    public int TripId { get; set; }
    public virtual Trip? Trip { get; set; }

    // Nullable - folosit în Sprint 2
    public string? AssignedUserId { get; set; }
    public virtual ApplicationUser? AssignedUser { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public virtual ICollection<ActivityMedia> MediaItems { get; set; } = new List<ActivityMedia>();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.HasValue && EndDate.HasValue && EndDate <= StartDate)
        {
            yield return new ValidationResult(
                "Data de sfârșit trebuie să fie după data de început",
                new[] { nameof(EndDate) });
        }
    }
}