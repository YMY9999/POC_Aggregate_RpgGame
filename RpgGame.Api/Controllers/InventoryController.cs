using MediatR;
using Microsoft.AspNetCore.Mvc;
using RpgGame.Api.Requests;
using RpgGame.Application.Commands;
using RpgGame.Application.Queries;

namespace RpgGame.Api.Controllers
{
    [ApiController]
    [Route("api/characters")]
    public class InventoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public InventoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("{characterId}/inventory/pickup")]
        public async Task<IActionResult> PickUpItem(Guid characterId, [FromBody] PickUpItemRequest request)
        {
            try
            {
                var itemId = Guid.NewGuid();
                var command = new PickUpItemCommand(characterId, itemId, request.ItemName, request.ItemWeight);

                await _mediator.Send(command);
                return Ok(new { Message = "Item added to inventory." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        [HttpGet("{characterId}/inventory")]
        public async Task<IActionResult> GetInventory(Guid characterId)
        {
            var result = await _mediator.Send(new GetCharacterInventoryQuery(characterId));
            return result != null ? Ok(result) : NotFound();
        }
    }
}
