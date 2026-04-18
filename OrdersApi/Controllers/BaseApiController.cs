using Microsoft.AspNetCore.Mvc;

namespace OrdersApi.Controllers
{
    [ApiController]
    [Produces("application/json")]
    public abstract class BaseApiController : ControllerBase
    {
        protected readonly ILogger _logger;

        protected BaseApiController(ILogger logger)
        {
            _logger = logger;
        }

        // Returns a structured 404 Not Found ProblemDetails response
        protected IActionResult NotFoundProblem(string detail, string instance = "")
        {
            _logger.LogWarning("Resource not found: {Detail}", detail);
            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Resource Not Found",
                Detail = detail,
                Instance = string.IsNullOrEmpty(instance) ? HttpContext.Request.Path : instance
            };
            return NotFound(problem);
        }

        // Returns a structured 400 Bad Request ProblemDetails response
        protected IActionResult BadRequestProblem(string detail)
        {
            _logger.LogWarning("Bad request: {Detail}", detail);
            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Bad Request",
                Detail = detail,
                Instance = HttpContext.Request.Path
            };
            return BadRequest(problem);
        }

        // Returns a structured 500 Server Error ProblemDetails response
        protected IActionResult ServerErrorProblem(string detail)
        {
            _logger.LogError("Server error: {Detail}", detail);
            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Internal Server Error",
                Detail = detail,
                Instance = HttpContext.Request.Path
            };
            return StatusCode(StatusCodes.Status500InternalServerError, problem);
        }

        // Returns a structured validation error ProblemDetails response
        protected IActionResult ValidationProblem(string detail)
        {
            _logger.LogWarning("Validation error: {Detail}", detail);
            var problem = new ValidationProblemDetails(ModelState)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation Error",
                Detail = detail,
                Instance = HttpContext.Request.Path
            };
            return BadRequest(problem);
        }
    }
}
