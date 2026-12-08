using InventoryBackoffice.Application.Inventory.Abstractions;
using InventoryBackoffice.Application.Inventory.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace InventoryBackoffice.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public sealed class InventoryController(IInventoryService inventoryService) : ControllerBase
    {
        private readonly IInventoryService _inventoryService = inventoryService;

        [HttpGet("products/{productId:int}")]
        public async Task<ActionResult<IReadOnlyList<StockItemDto>>> GetByProduct([FromRoute] int productId, CancellationToken cancellation)
        {
            try
            {
                if (productId < 1) return BadRequest("Invalid ProductId param");

                var items = await _inventoryService.GetStockByProductAsync(productId, cancellation);

                return Ok(items);
            }
            catch
            {
                throw;
            }
        }

        [HttpPost("adjustments")]
        public async Task<ActionResult<AdjustStockResponse>> AdjustStock([FromBody] AdjustStockRequest request,CancellationToken cancellationToken)
        {
            try
            {
                var response = await _inventoryService.AdjustQuantityAsync(request, cancellationToken);
                return Ok(response);
            }
            catch
            {
                throw;
            }
        }
    }
}
