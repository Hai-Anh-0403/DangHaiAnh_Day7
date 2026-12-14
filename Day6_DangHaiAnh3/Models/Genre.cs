using System.ComponentModel.DataAnnotations;

namespace Day6_DuongVietNam2.Models
{
    public class Genre
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
    }
}
