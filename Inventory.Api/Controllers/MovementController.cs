using Inventory.Application.Interfaces;
using Inventory.Application.Movements.Commands;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ConcurrencyException = Inventory.Application.Exceptions.ConcurrencyException;
namespace Inventory.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MovementController : ControllerBase
{
    private readonly IMovementService _movementService;
    public MovementController(IMovementService movementService)
    {
        _movementService = movementService;
    }
    /// <summary>
    /// Registers an inventory movement.
    /// </summary>
    /// <param name="command">
    /// Quantity: Number of units.
    /// MovementType: Movement type (IN or OUT).
    /// ProductId: Product identifier.
    /// </param>
    [HttpPost]
    public async Task<IActionResult> Register(
    [FromBody] RegisterMovementCommand command)
    {
        try
        {
            var movementId = await _movementService.RegisterAsync(command);

            return StatusCode(StatusCodes.Status201Created, new
            {
                id = movementId,
                message = "Movement registered successfully."
            });
        }
        catch (ConcurrencyException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}