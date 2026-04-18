using OrdersApi.ServiceContracts.DTO;

namespace OrdersApi.ServiceContracts.OrderItems
{
    public interface IOrderItemService
    {
        Task<IEnumerable<OrderItemResponse>> GetAllOrderItemsAsync(Guid orderId);
        Task<OrderItemResponse?> GetOrderItemByIdAsync(Guid orderId, Guid id);
        Task<OrderItemResponse?> AddOrderItemAsync(Guid orderId, OrderItemAddRequest request);
        Task<OrderItemResponse?> UpdateOrderItemAsync(Guid orderId, Guid id, OrderItemUpdateRequest request);
        Task<bool> DeleteOrderItemAsync(Guid orderId, Guid id);
        Task<bool> OrderExistsAsync(Guid orderId);
    }
}
