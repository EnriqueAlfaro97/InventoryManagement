using Inventory.Application.Orders.Commands;
using Inventory.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly CreateOrderCommand _createCommand;
        private readonly UpdateOrderStatusCommand _updateStatusCommand;
        private readonly UpdateOrderPriceCommand _updatePriceCommand;

        public OrdersController(
            CreateOrderCommand createCommand,
            UpdateOrderStatusCommand updateStatusCommand,
            UpdateOrderPriceCommand updatePriceCommand)
        {
            _createCommand = createCommand;
            _updateStatusCommand = updateStatusCommand;
            _updatePriceCommand = updatePriceCommand;
        }

        // POST: api/orders
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
        {
            var (success, message, order) = await _createCommand.ExecuteAsync(request);

            if (!success)
                return BadRequest(new { message });

            return CreatedAtAction(nameof(GetById), new { id = order!.Id }, new
            {
                message,
                orderId = order.Id,
                total = order.Total,
                status = order.Status
            });
        }

        // PUT: api/orders/{id}/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] OrderStatus newStatus)
        {
            var request = new UpdateOrderStatusRequest(id, newStatus);
            var (success, message) = await _updateStatusCommand.ExecuteAsync(request);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }

        // PUT: api/orders/{id}/price
        [HttpPut("{id}/price")]
        public async Task<IActionResult> UpdatePrice(int id, [FromBody] decimal newTotal)
        {
            var request = new UpdateOrderPriceRequest(id, newTotal);
            var (success, message) = await _updatePriceCommand.ExecuteAsync(request);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }

        // GET: api/orders/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            // Este endpoint es para satisfacer el CreatedAtAction
            // En una implementación real, consultarías el repositorio
            return Ok(new
            {
                id,
                message = "Use el endpoint POST para crear o consulte la base de datos directamente"
            });
        }
    }
}
