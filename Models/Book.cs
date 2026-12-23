using System.ComponentModel.DataAnnotations;

namespace Book_Management_System.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Book title is required.")]
        [StringLength(50)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required.")]
        [StringLength(50)]
        public string Author { get; set; } = string.Empty;

        [StringLength(50)]
        public string Description { get; set; } = string.Empty;

        [StringLength(50)]
        public string Publisher { get; set; } = string.Empty;

        // Available or Issued
        [StringLength(50)]
        public string Status { get; set; } = "Available";

        [StringLength(50)]
        public string Category { get; set; } = string.Empty;
    }
}
