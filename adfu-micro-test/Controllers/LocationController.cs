using adfu_micro_test.Data;
using adfu_micro_test.Models;
using adfu_micro_test.Services;
using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite;
using NetTopologySuite.Geometries;
using System;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace adfu_micro_test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly UserDbContext _context;
        private readonly IGeocodingService _geoService;
        private readonly GeometryFactory _geometryFactory;
        public LocationController(UserDbContext context, IGeocodingService geoService)
        {
            _context = context;
            _geoService = geoService;
            // Initialize Factory for SRID 4326 (WGS 84 - GPS Standard)
            _geometryFactory = NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);
        }

        // SCENARIO 1: Register User with Lat/Long
        [HttpPost("register")]
        public async Task<IActionResult> SaveLocation([FromBody] UserDto userDto)
        {
            // 1. GEOCODING: Convert Address to Lat/Long using the cached service
            var coords = await _geoService.GetCoordinatesAsync(userDto.Address);

            // 2. VALIDATION: Handle case where address could not be found
            if (coords == null)
            {
                return BadRequest($"Could not determine coordinates for the address: {userDto.Address}");
            }

            // 3. DATABASE SAVE
            var user = new User
            {
                Username = userDto.Username,
                Address = userDto.Address,

                // Use the calculated coordinates to create the spatial Point
                // Remember NTS uses (Longitude, Latitude) order!
                Location = _geometryFactory.CreatePoint(new Coordinate(coords.Value.Lon, coords.Value.Lat))
            };

            _context.Users.Add(user);
            // You might want to wrap this in a try-catch for DB errors
            await _context.SaveChangesAsync();

            // Optional: Return the calculated coordinates back to the client
            return Ok(new
            {
                Message = "User registered successfully",
                CalculatedLatitude = coords.Value.Lat,
                CalculatedLongitude = coords.Value.Lon
            });
        }

        // SCENARIO 2: Search by Location Name & Radius
        [HttpGet("search")]
        public async Task<IActionResult> Search(string locationName, double radiusKm = 10)
        {
            // 1. Get Coords from Google (or Cache)
            var coords = await _geoService.GetCoordinatesAsync(locationName);
            if (coords == null) return NotFound("Location not found");

            // 2. Create Search Point
            var searchPoint = _geometryFactory.CreatePoint(new Coordinate(coords.Value.Lon, coords.Value.Lat));

            // 3. Execute Spatial Query
            // SQL Server geography calculates distance in Meters
            double radiusMeters = radiusKm * 1000;

            var users = await _context.Users
                .Where(u => u.Location.IsWithinDistance(searchPoint, radiusMeters))
                .OrderBy(u => u.Location.Distance(searchPoint))
                .Select(u => new
                {
                    u.Username,
                    u.Address,
                    DistanceKm = Math.Round(u.Location.Distance(searchPoint) / 1000, 2),
                    Lat = u.Location.Y,
                    Lng = u.Location.X
                })
                .ToListAsync();

            return Ok(new
            {
                SearchCenter = locationName,
                Results = users
            });
        }
    }
}
