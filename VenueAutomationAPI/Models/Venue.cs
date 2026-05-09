using Microsoft.EntityFrameworkCore.Update.Internal;
using System.Runtime.CompilerServices;

namespace VenueAutomationAPI.Models;

public class Venue
{
    public Guid Id { get; init; }
    public string Name { get; private set; }
    public string Category { get; private set; }
    public string Location { get; private set; }
    public string Source { get; private set; }
    public DateTime RetrievedAt { get; init; }
    public bool IsActive { get; private set; }
    public string? Description { get; private set; }

    public Venue(string name, string category, string location, string source, string? description = null)
    {
        Id = Guid.NewGuid();
        Name = name;
        Category = category;
        Location = location;
        Source = source;
        RetrievedAt = DateTime.UtcNow;
        IsActive = true;
        Description = description;
    }

    public void Update(string name, string category, string location, string? description)
    {
        Name = name;
        Category = category;
        Location = location;
        Description = description;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }
}
