using System;
using System.ComponentModel.DataAnnotations;

namespace anithaapp.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required]
        [StringLength(1000)]
        public string Content { get; set; }

        public DateTime DateTime { get; set; } = DateTime.Now;

        // Match jokes.Id type
        [Required]
        public string JokeId { get; set; }

        // Who created the comment
        public string? UserId { get; set; }
        public string? UserName { get; set; }

        // Navigation property to parent joke
        public jokes? joke { get; set; }
    }
}
