using AutoMapper;
using Microsoft.EntityFrameworkCore;
using VenueAutomationAPI.Data;
using VenueAutomationAPI.Models;
using static VenueAutomationAPI.DTOs.VenueDtos;

namespace VenueAutomationAPI.Services;

public class VenueService : IVenueService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public VenueService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<VenueDto>> GetAllAsync()
    {
        var venues = await _context.Venues
            .AsNoTracking()
            .Where(v => v.IsActive)
            .ToListAsync();

        return _mapper.Map<IEnumerable<VenueDto>>(venues);
    }

    public async Task<VenueDto> GetByIdAsync(Guid id)
    {
        var venue = await GetVenueOrThrowAsync(id);

        return _mapper.Map<VenueDto>(venue);
    }

    public async Task<VenueDto> CreateAsync(CreateVenueDto createVenueDto)
    {
        var venue = _mapper.Map<Venue>(createVenueDto);

        await _context.Venues.AddAsync(venue);
        await _context.SaveChangesAsync();

        return _mapper.Map<VenueDto>(venue);
    }

    public async Task UpdateAsync(Guid id, UpdateVenueDto updateVenueDto)
    {
        var venue = await GetVenueOrThrowAsync(id);

        venue.Update(updateVenueDto.Name, updateVenueDto.Category, updateVenueDto.Location, updateVenueDto.Description);

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var venue = await GetVenueOrThrowAsync(id);

        venue.Deactivate();

        await _context.SaveChangesAsync();
    }

    private async Task<Venue> GetVenueOrThrowAsync(Guid id)
    {
        var venue = await _context.Venues.FirstOrDefaultAsync(v => v.Id == id);

        if (venue is null)
            throw new KeyNotFoundException($"El Venue con id {id} no fue encontrado.");

        return venue;
    }
}
