using System.ComponentModel.DataAnnotations;

namespace OrdersApi.ServiceContracts.DTO
{
    // Response DTO
    public class OrderResponse
    {
        public Guid OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
    }

    // Add Request DTO
    public class OrderAddRequest
    {
        [Required(ErrorMessage = "CustomerName is required.")]
        [MaxLength(50, ErrorMessage = "CustomerName cannot exceed 50 characters.")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "OrderDate is required.")]
        public DateTime OrderDate { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "TotalAmount must be a positive number.")]
        public decimal TotalAmount { get; set; }
    }

    // Update Request DTO
    public class OrderUpdateRequest
    {
        public Guid OrderId { get; set; }

        [Required(ErrorMessage = "CustomerName is required.")]
        [MaxLength(50, ErrorMessage = "CustomerName cannot exceed 50 characters.")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "OrderDate is required.")]
        public DateTime OrderDate { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "TotalAmount must be a positive number.")]
        public decimal TotalAmount { get; set; }
    }
}

