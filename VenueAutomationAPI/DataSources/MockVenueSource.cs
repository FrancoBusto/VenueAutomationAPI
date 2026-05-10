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
            new Venue("Café Central", "Café", "Tucumán", "Mock"),
            new Venue("Café LaBajada", "Cafetería", "Tucumán", "Café histórico en el centro")
        };


        return Task.FromResult(data);
    }

    //new Venue("Café Central", "Cafetería", "Tucumán", "Café histórico en el centro")
    //new Venue("Café Central", "Cafetería", "Tucumán", "Otra descripcion"),
    //new Venue("Central Café", "Cafetería", "Tucumán", "Nombre invertido"),
    //new Venue("Café Central", "Cafetería", "Salta", "Sucursal en otra provincia"),
    //new Venue("Bar Irlanda Tucumán", "Bar", "Tucumán", "Pub irlandés"),
    //new Venue("Irlanda Bar", "Bar", "Tucumán", "Bar estilo irlandés"),
    //new Venue("Irlandés Night Bar", "Bar", "Tucumán", "Bar nocturno")
}
