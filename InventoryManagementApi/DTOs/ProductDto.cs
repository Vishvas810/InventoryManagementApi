using System.ComponentModel.DataAnnotations;

namespace InventoryManagementApi.DTOs
{
    public class ProductCreateDto
    {
        [Required]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters.")]
        public string Name { get; set; } = null!;

        [MaxLength(50)]
        public string? SKU { get; set; }

        [Range(0, 99999, ErrorMessage = "Quantity must be between 0 and 99,999.")]
        public int? Quantity { get; set; }

        [Range(0.00, 100000.00, ErrorMessage = "Price must be between 0 and 100,000.")]
        public decimal Price { get; set; }
    }

    public class ProductUpdateDto
    {
        [Required]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters.")]
        public string Name { get; set; } = null!;

        [Range(0, 99999, ErrorMessage = "Quantity must be between 0 and 99,999.")]
        public int? Quantity { get; set; }

        [Range(0.00, 100000.00, ErrorMessage = "Price must be between 0 and 100,000.")]
        public decimal Price { get; set; }
    }
    public class ProductResponseDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters.")]
        public string Name { get; set; } = null!;

        [Range(0, 99999, ErrorMessage = "Quantity must be between 0 and 99,999.")]
        public int? Quantity { get; set; }

        [Range(0.00, 100000.00, ErrorMessage = "Price must be between 0 and 100,000.")]
        public decimal Price { get; set; }
    }
}
