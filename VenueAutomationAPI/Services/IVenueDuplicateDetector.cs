using VenueAutomationAPI.Models;

namespace VenueAutomationAPI.Services;

public interface IVenueDuplicateDetector
{
    Task<bool> IsDuplicateAsync(Venue venue);
}
