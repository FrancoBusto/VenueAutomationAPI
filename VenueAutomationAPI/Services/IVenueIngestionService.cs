namespace VenueAutomationAPI.Services;

public interface IVenueIngestionService
{
    Task<int> SyncAsync();
}
