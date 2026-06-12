using System.ComponentModel.DataAnnotations;

namespace Individual_project_3_EL.Models
{
    public class MaterialStock
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MaterialId { get; set; }
        public Material? Material { get; set; }

        [Required]
        public decimal CurrentBalance { get; set; } = 0.00m;
    }
}