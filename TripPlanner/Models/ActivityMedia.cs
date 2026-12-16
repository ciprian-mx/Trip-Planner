using System.ComponentModel.DataAnnotations;

namespace TripPlanner.Models;

public class ActivityMedia
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ActivityId { get; set; }
    public virtual Activity? Activity { get; set; }

    [Required(ErrorMessage = "Tipul media este obligatoriu")]
    [Display(Name = "Tip media")]
    public ActivityMediaType MediaType { get; set; }

    [Required(ErrorMessage = "Calea fișierului sau URL-ul este obligatoriu")]
    [StringLength(500, ErrorMessage = "Calea sau URL-ul nu poate avea mai mult de 500 de caractere")]
    [Display(Name = "Cale fișier sau URL")]
    public string UrlOrPath { get; set; } = string.Empty;
}