using System.ComponentModel.DataAnnotations;

namespace Individual_project_3_EL.Models
{
    public class Client
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Client name is required!")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Registration number is required!")]
        public string RegistrationNumber { get; set; }

        [Required(ErrorMessage = "Country is required!")]
        public string Country { get; set; }

        public string? OfficeAddress { get; set; }
        public string? DeliveryAddress { get; set; }
    }
}