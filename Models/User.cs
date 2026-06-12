using System.ComponentModel.DataAnnotations;

namespace Individual_project_3_EL.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty; // Drošībai šifrēta parole

        [Required]
        public string Role { get; set; } = "Employee";
    }
}