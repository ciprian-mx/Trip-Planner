using System.ComponentModel.DataAnnotations;

namespace TripPlanner.Models;

public class Trip : IValidatableObject
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Titlul este obligatoriu")]
    [StringLength(100, ErrorMessage = "Titlul nu poate avea mai mult de 100 de caractere")]
    [Display(Name = "Titlu")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Destinația este obligatorie")]
    [StringLength(100, ErrorMessage = "Destinația nu poate avea mai mult de 100 de caractere")]
    [Display(Name = "Destinație")]
    public string Destination { get; set; } = string.Empty;

    [Required(ErrorMessage = "Descrierea este obligatorie")]
    [StringLength(1000, ErrorMessage = "Descrierea nu poate avea mai mult de 1000 de caractere")]
    [Display(Name = "Descriere")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Data de început este obligatorie")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de început")]
    public DateTime? StartDate { get; set; }

    [Required(ErrorMessage = "Data de sfârșit este obligatorie")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de sfârșit")]
    public DateTime? EndDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public string? OrganizerId { get; set; }
    public virtual ApplicationUser? Organizer { get; set; }

    public virtual ICollection<TripParticipant> TripParticipants { get; set; } = new List<TripParticipant>();
    public virtual ICollection<Activity> Activities { get; set; } = new List<Activity>();
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.HasValue && EndDate.HasValue && EndDate < StartDate)
        {
            yield return new ValidationResult(
                "Data de sfârșit nu poate fi înaintea datei de început",
                new[] { nameof(EndDate) });
        }
    }
}