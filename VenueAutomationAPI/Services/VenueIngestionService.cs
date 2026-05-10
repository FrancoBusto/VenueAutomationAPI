using Microsoft.EntityFrameworkCore;
using VenueAutomationAPI.Data;
using VenueAutomationAPI.DataSources;

namespace VenueAutomationAPI.Services;

public class VenueIngestionService : IVenueIngestionService
{
    private readonly MockVenueSource _source;
    private readonly ApplicationDbContext _context;
    private readonly IVenueDuplicateDetector _duplicateDetector;

    public VenueIngestionService(MockVenueSource source, ApplicationDbContext context, IVenueDuplicateDetector duplicateDetector)
    {
        _source = source;
        _context = context;
        _duplicateDetector = duplicateDetector;
    }

    public async Task<int> SyncAsync()
    {
        var venues = await _source.GetVenuesAsync();

        int processed = 0;

        foreach(var venue in venues)
        {

            var exists = await _duplicateDetector.IsDuplicateAsync(venue);

            await Task.Delay(5000);

            if (!exists)
            {
                await _context.Venues.AddAsync(venue);
                processed++;
            }
        }

        await _context.SaveChangesAsync();

        return processed;
    }
}
