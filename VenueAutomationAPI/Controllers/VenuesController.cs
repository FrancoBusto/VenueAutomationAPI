using Microsoft.AspNetCore.Mvc;
using VenueAutomationAPI.Services;
using static VenueAutomationAPI.DTOs.VenueDtos;

namespace VenueAutomationAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VenuesController : ControllerBase
{
    private readonly IVenueService _venueService;
    private readonly IVenueIngestionService _venueIngestionService;

    public VenuesController(IVenueService venueService, IVenueIngestionService venueIngestionService)
    {
        _venueService = venueService;
        _venueIngestionService = venueIngestionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var venues = await _venueService.GetAllAsync();

        return Ok(venues);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var venue = await _venueService.GetByIdAsync(id);

        return Ok(venue);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVenueDto createVenueDto)
    {
        var venue = await _venueService.CreateAsync(createVenueDto);

        return CreatedAtAction(nameof(GetById), new { id = venue.Id }, venue);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateVenueDto updateVenueDto)
    {
        await _venueService.UpdateAsync(id, updateVenueDto);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _venueService.DeleteAsync(id);

        return NoContent();
    }

    [HttpPost("sync")]
    public async Task<IActionResult> Sync()
    {
        var processed = await _venueIngestionService.SyncAsync();

        return Ok(new
        {
            message = "Sincronizacion completada",
            processed
        });
    }
}
