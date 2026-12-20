using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Petopia.BLL.DTOs;
using Petopia.DAL.EF;
using Petopia.DAL.Models;

namespace Petopia.BLL.Services;

public class AdoptionService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public AdoptionService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<List<AdoptionResponseDto>> GetAllAsync()
    {
        var items = await _db.AdoptionApplications
            .AsNoTracking()
            .OrderByDescending(a => a.SubmittedAtUtc)
            .ToListAsync();

        return _mapper.Map<List<AdoptionResponseDto>>(items);
    }

    public async Task<AdoptionResponseDto?> GetByIdAsync(int id)
    {
        var item = await _db.AdoptionApplications
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        return item is null ? null : _mapper.Map<AdoptionResponseDto>(item);
    }

    public async Task<AdoptionResponseDto?> CreateAsync(int applicantUserId, CreateAdoptionDto dto)
    {
        var petExists = await _db.Pets.AnyAsync(p => p.Id == dto.PetId);
        if (!petExists)
            return null;

        var application = _mapper.Map<AdoptionApplication>(dto);
        application.ApplicantUserId = applicantUserId;
        application.Status = "Pending";
        application.SubmittedAtUtc = DateTime.UtcNow;

        _db.AdoptionApplications.Add(application);
        await _db.SaveChangesAsync();

        return _mapper.Map<AdoptionResponseDto>(application);
    }

    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        var application = await _db.AdoptionApplications.FirstOrDefaultAsync(a => a.Id == id);
        if (application is null)
            return false;

        application.Status = status;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var application = await _db.AdoptionApplications.FirstOrDefaultAsync(a => a.Id == id);
        if (application is null)
            return false;

        _db.AdoptionApplications.Remove(application);
        await _db.SaveChangesAsync();
        return true;
    }
}