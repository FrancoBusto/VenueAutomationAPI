namespace VenueAutomationAPI.DTOs;

public class VenueDtos
{
    public record VenueDto(
        Guid Id,
        string Name,
        string Category,
        string Location,
        string Source,
        DateTime RetrievedAt,
        bool IsActive,
        string? Description
        );

    public record CreateVenueDto(
        string Name,
        string Category,
        string Location,
        string Source,
        string? Description
        );

    public record UpdateVenueDto(
        string Name,
        string Category,
        string Location,
        string? Description
        );
}
