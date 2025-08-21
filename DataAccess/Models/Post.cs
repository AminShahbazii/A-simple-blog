

using System.ComponentModel.DataAnnotations;

namespace DataAccess.Models
{
    public class Post
    {
        public int Id { get; set; }
        [Required]
        [MinLength(5)]
        [MaxLength(100)]
        public string Title { get; set; }
        [Required]
        [MinLength(50)]
        public string Content { get; set; }
        public string? Author { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Boolean IsPublished { get; set; } = false;
    }
}
