using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MikePhones.Application.DTOs.SellPhones;
using MikePhones.Application.Interfaces.Services;

namespace MikePhones.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SellPhonesController(IPhoneSellService phoneSellService) : ControllerBase
{
    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<PhoneSellRequestDto>> Create([FromBody] CreatePhoneSellRequestDto request, CancellationToken cancellationToken)
    {
        try
        {
            var created = await phoneSellService.CreateAsync(request, cancellationToken);
            return Ok(created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IReadOnlyList<PhoneSellRequestDto>>> GetAll(CancellationToken cancellationToken)
    {
        var requests = await phoneSellService.GetAllAsync(cancellationToken);
        return Ok(requests);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdatePhoneSellStatusRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var updated = await phoneSellService.UpdateStatusAsync(id, request.Status, cancellationToken);
            return updated ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
