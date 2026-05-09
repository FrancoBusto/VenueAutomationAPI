using AutoMapper;
using VenueAutomationAPI.Models;
using static VenueAutomationAPI.DTOs.VenueDtos;

namespace VenueAutomationAPI.Mappings;

public class VenueProfile : Profile
{
    public VenueProfile()
    {
        CreateMap<Venue, VenueDto>();
        CreateMap<CreateVenueDto, Venue>();
    }
}
