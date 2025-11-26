using System.Text.Json.Serialization;

namespace adfu_micro_test.Models;

public class GoogleGeoResponse
{
    [JsonPropertyName("results")]
    public List<GeoResult> Results { get; set; }
    [JsonPropertyName("status")]
    public string Status { get; set; }
}

public class GeoResult
{
    [JsonPropertyName("geometry")]
    public GeoGeometry Geometry { get; set; }
}

public class GeoGeometry
{
    [JsonPropertyName("location")]
    public GeoLocation Location { get; set; }
}

public class GeoLocation
{
    [JsonPropertyName("lat")]
    public double Lat { get; set; }
    [JsonPropertyName("lng")]
    public double Lng { get; set; }
}

