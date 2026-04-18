using Microsoft.AspNetCore.Mvc;
using OrdersApi.ServiceContracts.DTO;
using OrdersApi.ServiceContracts.OrderItems;

namespace OrdersApi.Controllers
{
    [Route("api/orders/{orderId:guid}/items")]
    public class OrderItemsController : BaseApiController
    {
        private readonly IOrderItemService _orderItemService;

        public OrderItemsController(IOrderItemService orderItemService, ILogger<OrderItemsController> logger)
            : base(logger)
        {
            _orderItemService = orderItemService;
        }

        // GET /api/orders/{orderId}/items
        /// <summary>Retrieves all order items for a specific order.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<OrderItemResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllOrderItems(Guid orderId)
        {
            try
            {
                _logger.LogInformation("GET /api/orders/{OrderId}/items called", orderId);

                if (!await _orderItemService.OrderExistsAsync(orderId))
                    return NotFoundProblem($"Order with ID '{orderId}' was not found.");

                var items = await _orderItemService.GetAllOrderItemsAsync(orderId);
                return Ok(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetAllOrderItems");
                return ServerErrorProblem("An unexpected error occurred while retrieving order items.");
            }
        }

        // GET /api/orders/{orderId}/items/{id}
        /// <summary>Retrieves an order item by its ID.</summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(OrderItemResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrderItemById(Guid orderId, Guid id)
        {
            try
            {
                _logger.LogInformation("GET /api/orders/{OrderId}/items/{Id} called", orderId, id);

                if (!await _orderItemService.OrderExistsAsync(orderId))
                    return NotFoundProblem($"Order with ID '{orderId}' was not found.");

                var item = await _orderItemService.GetOrderItemByIdAsync(orderId, id);
                if (item == null)
                    return NotFoundProblem($"Order item with ID '{id}' was not found.");

                return Ok(item);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetOrderItemById");
                return ServerErrorProblem("An unexpected error occurred while retrieving the order item.");
            }
        }

        // POST /api/orders/{orderId}/items
        /// <summary>Adds a new order item to a specific order.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(OrderItemResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AddOrderItem(Guid orderId, [FromBody] OrderItemAddRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return ValidationProblem("One or more validation errors occurred.");

                _logger.LogInformation("POST /api/orders/{OrderId}/items called", orderId);

                var item = await _orderItemService.AddOrderItemAsync(orderId, request);
                if (item == null)
                    return NotFoundProblem($"Order with ID '{orderId}' was not found.");

                return CreatedAtAction(nameof(GetOrderItemById),
                    new { orderId, id = item.OrderItemId }, item);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in AddOrderItem");
                return ServerErrorProblem("An unexpected error occurred while adding the order item.");
            }
        }

        // PUT /api/orders/{orderId}/items/{id}
        /// <summary>Updates an existing order item.</summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(OrderItemResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateOrderItem(Guid orderId, Guid id, [FromBody] OrderItemUpdateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return ValidationProblem("One or more validation errors occurred.");

                if (request.OrderItemId != Guid.Empty && request.OrderItemId != id)
                    return BadRequestProblem("The ID in the request body does not match the route parameter.");

                _logger.LogInformation("PUT /api/orders/{OrderId}/items/{Id} called", orderId, id);

                if (!await _orderItemService.OrderExistsAsync(orderId))
                    return NotFoundProblem($"Order with ID '{orderId}' was not found.");

                var item = await _orderItemService.UpdateOrderItemAsync(orderId, id, request);
                if (item == null)
                    return NotFoundProblem($"Order item with ID '{id}' was not found.");

                return Ok(item);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in UpdateOrderItem");
                return ServerErrorProblem("An unexpected error occurred while updating the order item.");
            }
        }

        // DELETE /api/orders/{orderId}/items/{id}
        /// <summary>Deletes an order item.</summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteOrderItem(Guid orderId, Guid id)
        {
            try
            {
                _logger.LogInformation("DELETE /api/orders/{OrderId}/items/{Id} called", orderId, id);

                if (!await _orderItemService.OrderExistsAsync(orderId))
                    return NotFoundProblem($"Order with ID '{orderId}' was not found.");

                var deleted = await _orderItemService.DeleteOrderItemAsync(orderId, id);
                if (!deleted)
                    return NotFoundProblem($"Order item with ID '{id}' was not found.");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in DeleteOrderItem");
                return ServerErrorProblem("An unexpected error occurred while deleting the order item.");
            }
        }
    }
}