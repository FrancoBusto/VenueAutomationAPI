using VenueAutomationAPI.Models;

namespace VenueAutomationAPI.DataSources;

public class MockVenueSource
{
    public Task<List<Venue>> GetVenuesAsync()
    {
        var data = new List<Venue>
        {
            new Venue("Bar Irlanda", "Bar", "Tucuman", "Mock"),
            new Venue("Club 24", "Boliche", "Tucumán", "Mock"),
            new Venue("Café Central", "Café", "Tucumán", "Mock")
        };


        return Task.FromResult(data);
    }
}
