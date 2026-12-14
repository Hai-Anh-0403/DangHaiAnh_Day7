using System.ComponentModel.DataAnnotations;

namespace Day6_DuongVietNam2.Models;

public sealed class MovieDescriptionRequest
{
    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int GenreId { get; set; }

    public DateTime? ReleaseDate { get; set; }
}
