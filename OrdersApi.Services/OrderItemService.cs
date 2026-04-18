using Microsoft.Extensions.Logging;
using OrdersApi.Entities;
using OrdersApi.ServiceContracts.DTO;
using OrdersApi.ServiceContracts.OrderItems;
using Microsoft.EntityFrameworkCore;

namespace OrdersApi.Services
{
    public class OrderItemService : IOrderItemService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OrderItemService> _logger;

        public OrderItemService(ApplicationDbContext context, ILogger<OrderItemService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> OrderExistsAsync(Guid orderId)
        {
            return await _context.Orders.AnyAsync(o => o.OrderId == orderId);
        }

        public async Task<IEnumerable<OrderItemResponse>> GetAllOrderItemsAsync(Guid orderId)
        {
            _logger.LogInformation("Fetching all items for order ID: {OrderId}", orderId);
            var items = await _context.OrderItems
                .Where(oi => oi.OrderId == orderId)
                .ToListAsync();
            return items.Select(MapToResponse);
        }

        public async Task<OrderItemResponse?> GetOrderItemByIdAsync(Guid orderId, Guid id)
        {
            _logger.LogInformation("Fetching order item {ItemId} for order {OrderId}", id, orderId);
            var item = await _context.OrderItems
                .FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.OrderItemId == id);
            return item == null ? null : MapToResponse(item);
        }

        public async Task<OrderItemResponse?> AddOrderItemAsync(Guid orderId, OrderItemAddRequest request)
        {
            _logger.LogInformation("Adding order item to order ID: {OrderId}", orderId);

            if (!await OrderExistsAsync(orderId)) return null;

            var item = new OrderItem
            {
                OrderItemId = Guid.NewGuid(),
                OrderId = orderId,
                ProductName = request.ProductName,
                Quantity = request.Quantity,
                UnitPrice = request.UnitPrice,
                TotalPrice = request.Quantity * request.UnitPrice  // auto-calculated
            };

            _context.OrderItems.Add(item);
            await _context.SaveChangesAsync();

            return MapToResponse(item);
        }

        public async Task<OrderItemResponse?> UpdateOrderItemAsync(Guid orderId, Guid id, OrderItemUpdateRequest request)
        {
            _logger.LogInformation("Updating order item {ItemId} in order {OrderId}", id, orderId);

            var item = await _context.OrderItems
                .FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.OrderItemId == id);

            if (item == null) return null;

            item.ProductName = request.ProductName;
            item.Quantity = request.Quantity;
            item.UnitPrice = request.UnitPrice;
            item.TotalPrice = request.Quantity * request.UnitPrice;  // auto-recalculated

            await _context.SaveChangesAsync();
            return MapToResponse(item);
        }

        public async Task<bool> DeleteOrderItemAsync(Guid orderId, Guid id)
        {
            _logger.LogInformation("Deleting order item {ItemId} from order {OrderId}", id, orderId);

            var item = await _context.OrderItems
                .FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.OrderItemId == id);

            if (item == null) return false;

            _context.OrderItems.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        private static OrderItemResponse MapToResponse(OrderItem item) => new()
        {
            OrderItemId = item.OrderItemId,
            OrderId = item.OrderId,
            ProductName = item.ProductName,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice,
            TotalPrice = item.TotalPrice
        };
    }
}
