using System.ComponentModel.DataAnnotations;

namespace Individual_project_3_EL.Models
{
    public class Material
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Material code is required!")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Material name is required!")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Material type is required!")]
        public string Type { get; set; } = string.Empty;

        [Required(ErrorMessage = "Measurement unit is required!")]
        public string Unit { get; set; } = string.Empty;

        [Required(ErrorMessage = "Color is required!")]
        public string Color { get; set; } = string.Empty;

        [Required(ErrorMessage = "Size is required!")]
        public string Size { get; set; } = string.Empty;
    }
}