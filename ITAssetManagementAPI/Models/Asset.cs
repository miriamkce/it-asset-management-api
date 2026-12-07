
using System.ComponentModel.DataAnnotations;

namespace ITAssetManagementAPI.Models
{
    public class Asset
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Serial number is required.")]
        [StringLength(450, ErrorMessage = "Serial number cannot exceed 450 characters.")]
        public string SerialNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Manufacturer is required.")]
        public string Manufacturer { get; set; } = string.Empty;

        [Required(ErrorMessage = "Status is required.")]
        [RegularExpression(
            "^(Available|In Use|Maintenance|Retired)$",
            ErrorMessage = "Status must be Available, In Use, Maintenance or Retired.")]
        public string Status { get; set; } = "Available";

        public DateTime PurchaseDate { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999.99",
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "Purchase price must be non-negative and within the allowed range.")]
        public decimal PurchasePrice { get; set; }
    }
}
