using Microsoft.Extensions.Logging;
using OrdersApi.Entities;
using OrdersApi.ServiceContracts.DTO;
using OrdersApi.ServiceContracts.Orders;
using Microsoft.EntityFrameworkCore;

namespace OrdersApi.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OrderService> _logger;

        public OrderService(ApplicationDbContext context, ILogger<OrderService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<OrderResponse>> GetAllOrdersAsync()
        {
            _logger.LogInformation("Fetching all orders");
            var orders = await _context.Orders.ToListAsync();
            return orders.Select(MapToResponse);
        }

        public async Task<OrderResponse?> GetOrderByIdAsync(Guid id)
        {
            _logger.LogInformation("Fetching order with ID: {OrderId}", id);
            var order = await _context.Orders.FindAsync(id);
            return order == null ? null : MapToResponse(order);
        }

        public async Task<OrderResponse> AddOrderAsync(OrderAddRequest request)
        {
            _logger.LogInformation("Adding new order for customer: {CustomerName}", request.CustomerName);

            // Auto-generate order number: Order_{Year}_{SequentialNumber}
            int currentYear = DateTime.UtcNow.Year;
            int count = await _context.Orders
                .CountAsync(o => o.OrderNumber.StartsWith($"Order_{currentYear}_"));
            string orderNumber = $"Order_{currentYear}_{count + 1}";

            var order = new Order
            {
                OrderId = Guid.NewGuid(),
                OrderNumber = orderNumber,
                CustomerName = request.CustomerName,
                OrderDate = request.OrderDate,
                TotalAmount = request.TotalAmount
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return MapToResponse(order);
        }

        public async Task<OrderResponse?> UpdateOrderAsync(Guid id, OrderUpdateRequest request)
        {
            _logger.LogInformation("Updating order with ID: {OrderId}", id);

            var order = await _context.Orders.FindAsync(id);
            if (order == null) return null;

            order.CustomerName = request.CustomerName;
            order.OrderDate = request.OrderDate;
            order.TotalAmount = request.TotalAmount;

            await _context.SaveChangesAsync();
            return MapToResponse(order);
        }

        public async Task<bool> DeleteOrderAsync(Guid id)
        {
            _logger.LogInformation("Deleting order with ID: {OrderId}", id);

            var order = await _context.Orders.FindAsync(id);
            if (order == null) return false;

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return true;
        }

        private static OrderResponse MapToResponse(Order order) => new()
        {
            OrderId = order.OrderId,
            OrderNumber = order.OrderNumber,
            CustomerName = order.CustomerName,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount
        };
    }
}
