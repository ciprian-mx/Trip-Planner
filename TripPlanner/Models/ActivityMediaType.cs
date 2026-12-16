using System.ComponentModel.DataAnnotations;

namespace TripPlanner.Models;

public enum ActivityMediaType
{
    [Display(Name = "Imagine")]
    Image = 0,

    [Display(Name = "Video încărcat")]
    UploadedVideo = 1,

    [Display(Name = "Video embed")]
    EmbedVideo = 2
}