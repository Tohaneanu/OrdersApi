using Microsoft.AspNetCore.Mvc;
using OrdersApi.ServiceContracts.DTO;
using OrdersApi.ServiceContracts.Orders;

namespace OrdersApi.Controllers
{
    [Route("api/orders")]
    public class OrdersController : BaseApiController
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
            : base(logger)
        {
            _orderService = orderService;
        }

        // GET /api/orders
        /// <summary>Retrieves a list of all orders.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<OrderResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllOrders()
        {
            try
            {
                _logger.LogInformation("GET /api/orders called");
                var orders = await _orderService.GetAllOrdersAsync();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetAllOrders");
                return ServerErrorProblem("An unexpected error occurred while retrieving orders.");
            }
        }

        // GET /api/orders/{id}
        /// <summary>Retrieves an order by its ID.</summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrderById(Guid id)
        {
            try
            {
                _logger.LogInformation("GET /api/orders/{Id} called", id);
                var order = await _orderService.GetOrderByIdAsync(id);
                if (order == null)
                    return NotFoundProblem($"Order with ID '{id}' was not found.");
                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetOrderById");
                return ServerErrorProblem("An unexpected error occurred while retrieving the order.");
            }
        }

        // POST /api/orders
        /// <summary>Adds a new order.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddOrder([FromBody] OrderAddRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return ValidationProblem("One or more validation errors occurred.");

                _logger.LogInformation("POST /api/orders called");
                var order = await _orderService.AddOrderAsync(request);
                return CreatedAtAction(nameof(GetOrderById), new { id = order.OrderId }, order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in AddOrder");
                return ServerErrorProblem("An unexpected error occurred while adding the order.");
            }
        }

        // PUT /api/orders/{id}
        /// <summary>Updates an existing order.</summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateOrder(Guid id, [FromBody] OrderUpdateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return ValidationProblem("One or more validation errors occurred.");

                // Validate ID consistency
                if (request.OrderId != Guid.Empty && request.OrderId != id)
                    return BadRequestProblem("The ID in the request body does not match the route parameter.");

                _logger.LogInformation("PUT /api/orders/{Id} called", id);
                var order = await _orderService.UpdateOrderAsync(id, request);

                if (order == null)
                    return NotFoundProblem($"Order with ID '{id}' was not found.");

                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in UpdateOrder");
                return ServerErrorProblem("An unexpected error occurred while updating the order.");
            }
        }

        // DELETE /api/orders/{id}
        /// <summary>Deletes an order by its ID.</summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteOrder(Guid id)
        {
            try
            {
                _logger.LogInformation("DELETE /api/orders/{Id} called", id);
                var deleted = await _orderService.DeleteOrderAsync(id);
                if (!deleted)
                    return NotFoundProblem($"Order with ID '{id}' was not found.");
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in DeleteOrder");
                return ServerErrorProblem("An unexpected error occurred while deleting the order.");
            }
        }
    }
}
