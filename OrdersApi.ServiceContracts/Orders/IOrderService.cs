using OrdersApi.ServiceContracts.DTO;

namespace OrdersApi.ServiceContracts.Orders
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderResponse>> GetAllOrdersAsync();
        Task<OrderResponse?> GetOrderByIdAsync(Guid id);
        Task<OrderResponse> AddOrderAsync(OrderAddRequest request);
        Task<OrderResponse?> UpdateOrderAsync(Guid id, OrderUpdateRequest request);
        Task<bool> DeleteOrderAsync(Guid id);
    }
}
