using static VenueAutomationAPI.DTOs.VenueDtos;

namespace VenueAutomationAPI.Services;

public interface IVenueService
{
    Task<IEnumerable<VenueDto>> GetAllAsync();
    Task<VenueDto> GetByIdAsync(Guid id);
    Task<VenueDto> CreateAsync(CreateVenueDto createVenueDto);
    Task UpdateAsync(Guid id, UpdateVenueDto updateVenueDto);
    Task DeleteAsync(Guid id);
}
