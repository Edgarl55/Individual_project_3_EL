using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace Individual_project_3_EL.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        // ŠĪ RANDA TRŪKA UN TO VAJADZĒJA PIEVIENOT:
        [Required]
        public int ClientId { get; set; }

        [ForeignKey("ClientId")]
        public Client Client { get; set; } = null!;

        [Required]
        public string Status { get; set; } = "Draft";

        public string ModelNamesJson { get; set; } = "[]";
        public string ColorsJson { get; set; } = "[]";
        public string SizesJson { get; set; } = "[]";
        public string QuantitiesJson { get; set; } = "[]";
        public string PricesJson { get; set; } = "[]";

        [NotMapped]
        public List<string> ModelNames
        {
            get => JsonSerializer.Deserialize<List<string>>(ModelNamesJson) ?? new List<string>();
            set => ModelNamesJson = JsonSerializer.Serialize(value);
        }

        [NotMapped]
        public List<string> Colors
        {
            get => JsonSerializer.Deserialize<List<string>>(ColorsJson) ?? new List<string>();
            set => ColorsJson = JsonSerializer.Serialize(value);
        }

        [NotMapped]
        public List<string> Sizes
        {
            get => JsonSerializer.Deserialize<List<string>>(SizesJson) ?? new List<string>();
            set => SizesJson = JsonSerializer.Serialize(value);
        }

        [NotMapped]
        public List<int> Quantities
        {
            get => JsonSerializer.Deserialize<List<int>>(QuantitiesJson) ?? new List<int>();
            set => QuantitiesJson = JsonSerializer.Serialize(value);
        }

        [NotMapped]
        public List<decimal> Prices
        {
            get => JsonSerializer.Deserialize<List<decimal>>(PricesJson) ?? new List<decimal>();
            set => PricesJson = JsonSerializer.Serialize(value);
        }
    }
}