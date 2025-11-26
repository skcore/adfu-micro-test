namespace adfu_micro_test.Services;

public interface IGeocodingService
{
    Task<(double Lat, double Lon)?> GetCoordinatesAsync(string address);
}

