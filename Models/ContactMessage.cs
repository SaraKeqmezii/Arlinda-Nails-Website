using System.ComponentModel.DataAnnotations;

namespace ArlindaNails.Models
{
    public class ContactMessage
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Emri është i detyrueshëm")]
        [Display(Name = "Emri")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email është i detyrueshëm")]
        [EmailAddress(ErrorMessage = "Formati i emailit nuk është i saktë")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Telefon")]
        [Phone]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Subjekti është i detyrueshëm")]
        [Display(Name = "Subjekti")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mesazhi është i detyrueshëm")]
        [Display(Name = "Mesazhi")]
        public string Message { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.Now;

        public bool IsRead { get; set; } = false;
    }
}
