using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;
using VenueAutomationAPI.Data;
using VenueAutomationAPI.Models;

namespace VenueAutomationAPI.Services;

public class AiVenueDuplicateDetector : IVenueDuplicateDetector
{
    private readonly HttpClient _httpClient;
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AiVenueDuplicateDetector(HttpClient httpClient, ApplicationDbContext context, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _context = context;
        _configuration = configuration;
    }

    public async Task<bool> IsDuplicateAsync(Venue venue)
    {
        var existingVenues = await _context.Venues.ToListAsync();

        foreach(var existingVenue in existingVenues)
        {
            var prompt = $"""
            ¿Representan estos lugares el mismo sitio?

            Lugar 1:
            Nombre: {venue.Name}
            Ubicación: {venue.Location}

            Lugar 2:
            Nombre: {existingVenue.Name}
            Ubicación: {existingVenue.Location}

            Responde SOLO con SÍ o NO
            """;

            var apiKey = _configuration["Gemini:ApiKey"];

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.1-flash-lite:generateContent?key={apiKey}";

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new
                            {
                                text = prompt
                            }
                        }
                    }
                }
            };

            var json = JsonSerializer.Serialize(requestBody);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);

            var responseContent = await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(responseContent);

            if (!document.RootElement.TryGetProperty("candidates", out var candidates) ||
                candidates.GetArrayLength() == 0)
            {
                continue;
            }

            var parts = candidates[0]
                .GetProperty("content")
                .GetProperty("parts");

            if (parts.GetArrayLength() == 0)
            {
                continue;
            }

            var answer = parts[0]
                .GetProperty("text")
                .GetString();

            if (string.IsNullOrWhiteSpace(answer))
                continue;

            answer = answer.Trim().ToUpperInvariant();

            if (answer == "SÍ" || answer == "SI")
            {
                return true;
            }

            await Task.Delay(3000);
        }

        return false;
    }
}
