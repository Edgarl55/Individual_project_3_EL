using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Individual_project_3_EL.Models
{
    public class Bom
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public string ModelName { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Draft";

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // DB glabājamie lauki
        public string MaterialIdsJson { get; set; } = "[]";
        public string MaterialNamesJson { get; set; } = "[]";
        public string ConsumptionNormsJson { get; set; } = "[]";

        // C# darba saraksti
        [NotMapped]
        public List<int> MaterialIds { get; set; } = new List<int>();

        [NotMapped]
        public List<string> MaterialNames { get; set; } = new List<string>();

        [NotMapped]
        public List<decimal> ConsumptionNorms { get; set; } = new List<decimal>();
    }
}