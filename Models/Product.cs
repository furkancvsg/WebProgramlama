using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebProgramlama.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public int Stock { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PurchasePrice { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CargoFee { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxRate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CommissionRate { get; set; }
        
        [NotMapped]
        public decimal CalculatedTargetPrice 
        { 
            get 
            {
                decimal netCost = PurchasePrice + CargoFee;
                decimal taxMultiplier = 1 + (TaxRate / 100m);
                decimal commissionDivider = 1 - (CommissionRate / 100m);
                
                if (commissionDivider <= 0) return netCost * taxMultiplier;

                return (netCost / commissionDivider) * taxMultiplier;
            } 
        }
    }
}