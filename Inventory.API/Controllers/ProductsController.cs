using Inventory.Application.Products.Commands;
using Inventory.Application.Products.Queries;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly CreateProductCommand _createCommand;
        private readonly UpdateProductCommand _updateCommand;
        private readonly GetProductsByStatusQuery _getByStatusQuery;

        public ProductsController(
            CreateProductCommand createCommand,
            UpdateProductCommand updateCommand,
            GetProductsByStatusQuery getByStatusQuery)  // Inyectar query
        {
            _createCommand = createCommand;
            _updateCommand = updateCommand;
            _getByStatusQuery = getByStatusQuery;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
        {
            try
            {
                var product = await _createCommand.ExecuteAsync(request);
                return CreatedAtAction(nameof(GetByStatus), new { status = product.Status }, product);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest request)
        {
            var updateRequest = request with { Id = id };
            var result = await _updateCommand.ExecuteAsync(updateRequest);

            if (!result)
                return NotFound(new { message = "Producto no encontrado" });

            return NoContent();
        }

        [HttpGet("by-status/{status}")]
        public async Task<IActionResult> GetByStatus(string status)
        {
            var products = await _getByStatusQuery.ExecuteAsync(status);
            return Ok(products);
        }
    }
}
