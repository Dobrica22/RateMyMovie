using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieCollectionAPI.Models
{
    public class Movie
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Range(1900, 2100)]
        public int ReleaseYear { get; set; }

        [Required]
        [StringLength(50)]
        public string Director { get; set; } = string.Empty;

        [Required]
        [Range(1, 1000)]
        public int DurationInMinutes { get; set; }

        [StringLength(50)]
        public string? Genre { get; set; }

        [Range(0, 10)]
        public double? Rating { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
