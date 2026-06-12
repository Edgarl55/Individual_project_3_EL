using System.ComponentModel.DataAnnotations;

namespace Individual_project_3_EL.Models
{
    public class Supplier
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Supplier name is required!")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Registration number is required!")]
        public string RegistrationNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Country is required!")]
        public string Country { get; set; } = string.Empty;

        public string? Address { get; set; }

        [Required(ErrorMessage = "Bank account number is required!")]
        public string BankAccountNumber { get; set; } = string.Empty;
    }
}