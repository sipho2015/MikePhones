using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MikePhones.Application.DTOs.Repairs;
using MikePhones.Application.Interfaces.Services;

namespace MikePhones.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RepairsController(IRepairService repairService) : ControllerBase
{
    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<RepairRequestDto>> Create([FromBody] CreateRepairRequestDto request, CancellationToken cancellationToken)
    {
        var created = await repairService.CreateAsync(request, cancellationToken);
        return Ok(created);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IReadOnlyList<RepairRequestDto>>> GetAll(CancellationToken cancellationToken)
    {
        var requests = await repairService.GetAllAsync(cancellationToken);
        return Ok(requests);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateRepairStatusRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var updated = await repairService.UpdateStatusAsync(id, request.Status, cancellationToken);
            return updated ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
