using Microsoft.EntityFrameworkCore;
using VenueAutomationAPI.Data;
using VenueAutomationAPI.Models;

namespace VenueAutomationAPI.Services;

public class BasicVenueDuplicateDetector : IVenueDuplicateDetector
{
    private readonly ApplicationDbContext _context;

    public BasicVenueDuplicateDetector(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> IsDuplicateAsync(Venue venue)
    {
        return await _context.Venues.AnyAsync(v => v.Name == venue.Name && v.Location == venue.Location);
    }
}
