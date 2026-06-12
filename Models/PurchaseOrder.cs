using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Individual_project_3_EL.Models
{
    public class PurchaseOrder
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        public int SupplierId { get; set; }

        [ForeignKey("SupplierId")]
        public Supplier? Supplier { get; set; }

        [Required]
        public string Status { get; set; } = "Sagatavošanā"; // Atbilst UML diagrammai

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // DB glabājamie JSON lauki rindām
        public string MaterialIdsJson { get; set; } = "[]";
        public string QuantitiesJson { get; set; } = "[]";
        public string PricesJson { get; set; } = "[]";

        // C# darba saraksti (NotMapped)
        [NotMapped]
        public List<int> MaterialIds { get; set; } = new List<int>();

        [NotMapped]
        public List<decimal> Quantities { get; set; } = new List<decimal>();

        [NotMapped]
        public List<decimal> Prices { get; set; } = new List<decimal>();
    }
}