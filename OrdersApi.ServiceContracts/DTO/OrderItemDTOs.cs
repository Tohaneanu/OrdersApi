using System.ComponentModel.DataAnnotations;

namespace OrdersApi.ServiceContracts.DTO
{
    // Response DTO
    public class OrderItemResponse
    {
        public Guid OrderItemId { get; set; }
        public Guid OrderId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }

    // Add Request DTO
    public class OrderItemAddRequest
    {
        [Required(ErrorMessage = "ProductName is required.")]
        [MaxLength(50, ErrorMessage = "ProductName cannot exceed 50 characters.")]
        public string ProductName { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be a positive number.")]
        public int Quantity { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "UnitPrice must be a positive number.")]
        public decimal UnitPrice { get; set; }
    }

    // Update Request DTO
    public class OrderItemUpdateRequest
    {
        public Guid OrderItemId { get; set; }

        [Required(ErrorMessage = "ProductName is required.")]
        [MaxLength(50, ErrorMessage = "ProductName cannot exceed 50 characters.")]
        public string ProductName { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be a positive number.")]
        public int Quantity { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "UnitPrice must be a positive number.")]
        public decimal UnitPrice { get; set; }
    }
}

