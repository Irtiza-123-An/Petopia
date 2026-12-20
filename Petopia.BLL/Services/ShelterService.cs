using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Petopia.BLL.DTOs;
using Petopia.DAL.EF;
using Petopia.DAL.Models;

namespace Petopia.BLL.Services;

public class ShelterService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public ShelterService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<List<ShelterResponseDto>> GetAllAsync()
    {
        var shelters = await _db.Shelters
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .ToListAsync();

        return _mapper.Map<List<ShelterResponseDto>>(shelters);
    }

    public async Task<ShelterResponseDto?> GetByIdAsync(int id)
    {
        var shelter = await _db.Shelters
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        return shelter is null ? null : _mapper.Map<ShelterResponseDto>(shelter);
    }

    public async Task<ShelterResponseDto> CreateAsync(CreateShelterDto dto)
    {
        var shelter = _mapper.Map<Shelter>(dto);
        _db.Shelters.Add(shelter);
        await _db.SaveChangesAsync();

        return _mapper.Map<ShelterResponseDto>(shelter);
    }

    public async Task<bool> UpdateAsync(int id, UpdateShelterDto dto)
    {
        var shelter = await _db.Shelters.FirstOrDefaultAsync(s => s.Id == id);
        if (shelter is null)
            return false;

        _mapper.Map(dto, shelter);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var shelter = await _db.Shelters.FirstOrDefaultAsync(s => s.Id == id);
        if (shelter is null)
            return false;

        _db.Shelters.Remove(shelter);
        await _db.SaveChangesAsync();
        return true;
    }
}