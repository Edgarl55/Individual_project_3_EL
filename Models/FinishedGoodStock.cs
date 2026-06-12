using System.ComponentModel.DataAnnotations;

namespace Individual_project_3_EL.Models
{
    public class FinishedGoodStock
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }
        public Order? Order { get; set; }

        [Required]
        public string ModelName { get; set; } = string.Empty;

        [Required]
        public int InStockQuantity { get; set; } = 0;

        [Required]
        public int ShippedQuantity { get; set; } = 0;
    }
}