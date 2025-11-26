
using adfu_micro_test.Models;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace adfu_micro_test.Services;

public class GoogleMapsService : IGeocodingService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly IMemoryCache _cache;

    public GoogleMapsService(HttpClient httpClient, IConfiguration configuration, IMemoryCache cache)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _cache = cache;
    }

    public async Task<(double Lat, double Lon)?> GetCoordinatesAsync(string address)
    {
        string cacheKey = $"geo_{address.ToLower().Trim()}";

        // 1. Check Cache
        if (_cache.TryGetValue(cacheKey, out (double Lat, double Lon) cached))
        {
            return cached;
        }

        // 2. Call Google API
        string apiKey = _configuration["GoogleMaps:ApiKey"];
        string url = $"https://maps.googleapis.com/maps/api/geocode/json?address={Uri.EscapeDataString(address)}&key={apiKey}";

        var response = await _httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode) return null;

        var json = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<GoogleGeoResponse>(json);

        if (data?.Status != "OK" || data.Results.Count == 0) return null;

        var loc = data.Results[0].Geometry.Location;
        var coords = (loc.Lat, loc.Lng);

        // 3. Save to Cache (24 hours)
        _cache.Set(cacheKey, coords, TimeSpan.FromHours(24));

        return coords;
    }
}

