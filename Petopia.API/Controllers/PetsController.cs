using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Petopia.DAL.EF;
using Petopia.DAL.Models;

namespace Petopia.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PetsController : ControllerBase
{
    private readonly AppDbContext _db;

    public PetsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<Pet>>> GetAll([FromQuery] int? categoryId)
    {
        var query = _db.Pets.AsNoTracking().Include(p => p.Category).AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        var pets = await query.ToListAsync();
        return Ok(pets);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<Pet>> GetById(int id)
    {
        var pet = await _db.Pets.AsNoTracking().Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        if (pet is null)
            return NotFound();

        return Ok(pet);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,ShelterManager")]
    public async Task<ActionResult<Pet>> Create([FromBody] Pet pet)
    {
        var categoryExists = await _db.Categories.AnyAsync(c => c.Id == pet.CategoryId);
        if (!categoryExists)
            return BadRequest(new { message = "Invalid CategoryId." });

        _db.Pets.Add(pet);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = pet.Id }, pet);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,ShelterManager")]
    public async Task<IActionResult> Update(int id, [FromBody] Pet updatedPet)
    {
        var pet = await _db.Pets.FirstOrDefaultAsync(p => p.Id == id);
        if (pet is null)
            return NotFound();

        var categoryExists = await _db.Categories.AnyAsync(c => c.Id == updatedPet.CategoryId);
        if (!categoryExists)
            return BadRequest(new { message = "Invalid CategoryId." });

        pet.Name = updatedPet.Name;
        pet.CategoryId = updatedPet.CategoryId;
        pet.Age = updatedPet.Age;
        pet.Breed = updatedPet.Breed;
        pet.Gender = updatedPet.Gender;
        pet.Status = updatedPet.Status;
        pet.Description = updatedPet.Description;

        await _db.SaveChangesAsync();
        return NoContent();
    }
}