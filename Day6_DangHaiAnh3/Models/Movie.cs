using System.ComponentModel.DataAnnotations;

namespace Day6_DuongVietNam2.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public DateTime ReleaseDate { get; set; }
        public TimeSpan Duration { get; set; }
        public int GenreId { get; set; }
    }
}
