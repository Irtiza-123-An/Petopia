using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Petopia.BLL.DTOs;
using Petopia.BLL.Services;

namespace Petopia.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AdoptionApplicationsController : ControllerBase
{
    private readonly AdoptionService _adoptionService;

    public AdoptionApplicationsController(AdoptionService adoptionService)
    {
        _adoptionService = adoptionService;
    }

    [HttpGet]
    public async Task<ActionResult<List<AdoptionResponseDto>>> GetAll()
    {
        return Ok(await _adoptionService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AdoptionResponseDto>> GetById(int id)
    {
        var item = await _adoptionService.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<AdoptionResponseDto>> Create([FromBody] CreateAdoptionDto dto)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var created = await _adoptionService.CreateAsync(userId, dto);
        if (created is null)
            return BadRequest("Pet does not exist.");

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}/status")]
    [Authorize(Roles = "Admin,ShelterManager")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateAdoptionStatusDto dto)
    {
        var updated = await _adoptionService.UpdateStatusAsync(id, dto.Status);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,ShelterManager")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _adoptionService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}