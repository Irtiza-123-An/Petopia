using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Petopia.BLL.DTOs;
using Petopia.BLL.Services;

namespace Petopia.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SheltersController : ControllerBase
{
    private readonly ShelterService _shelterService;

    public SheltersController(ShelterService shelterService)
    {
        _shelterService = shelterService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ShelterResponseDto>>> GetAll()
    {
        return Ok(await _shelterService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ShelterResponseDto>> GetById(int id)
    {
        var shelter = await _shelterService.GetByIdAsync(id);
        return shelter is null ? NotFound() : Ok(shelter);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,ShelterManager")]
    public async Task<ActionResult<ShelterResponseDto>> Create([FromBody] CreateShelterDto dto)
    {
        var created = await _shelterService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,ShelterManager")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateShelterDto dto)
    {
        var updated = await _shelterService.UpdateAsync(id, dto);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,ShelterManager")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _shelterService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}