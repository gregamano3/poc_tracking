using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using poc_tracking.Models.DTOs;
using poc_tracking.Models.Responses;
using poc_tracking.Models;
using poc_tracking.Contracts.Services;

namespace poc_tracking.Controllers
{
    /// <summary>
    /// Controller for managing driver locations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DriverLocationsController : BaseController
    {
        private readonly IDriverLocationService _driverLocationService;

        public DriverLocationsController(IDriverLocationService driverLocationService)
        {
            _driverLocationService = driverLocationService;
        }

        /// <summary>
        /// Updates the current location of a driver
        /// </summary>
        /// <param name="updateLocationDto">The location update data</param>
        /// <returns>The updated driver location</returns>
        [HttpPost("update-current")]
        [ProducesResponseType(typeof(ApiResponse<DriverCurrentLocationDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> UpdateCurrentLocation([FromBody] UpdateDriverLocationDto updateLocationDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                    return CreateResponse(400, "Validation failed", errors: errors);
                }

                var currentLocation = await _driverLocationService.UpdateDriverLocationAsync(
                    updateLocationDto.DriverId,
                    updateLocationDto.Latitude,
                    updateLocationDto.Longitude);

                var currentLocationDto = new DriverCurrentLocationDto
                {
                    DriverId = currentLocation.DriverId,
                    Latitude = currentLocation.Latitude,
                    Longitude = currentLocation.Longitude,
                    LastUpdated = DateTime.UtcNow
                };

                return CreateResponse(200, "Driver location updated successfully", currentLocationDto);
            }
            catch (ArgumentException ex)
            {
                return CreateResponse(400, ex.Message);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error updating driver location: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets the current location of a driver
        /// </summary>
        /// <param name="driverId">The driver ID</param>
        /// <returns>The current location of the driver</returns>
        [HttpGet("current/{driverId}")]
        [ProducesResponseType(typeof(ApiResponse<DriverCurrentLocationDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetCurrentLocation(Guid driverId)
        {
            try
            {
                var currentLocation = await _driverLocationService.GetLatestDriverLocationAsync(driverId);
                if (currentLocation == null)
                {
                    return CreateResponse(404, "Current location not found for this driver");
                }

                var currentLocationDto = new DriverCurrentLocationDto
                {
                    DriverId = currentLocation.DriverId,
                    Latitude = currentLocation.Latitude,
                    Longitude = currentLocation.Longitude,
                    LastUpdated = DateTime.UtcNow
                };

                return CreateResponse(200, "Current location retrieved successfully", currentLocationDto);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error retrieving current location: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets the location history of a driver
        /// </summary>
        /// <param name="driverId">The driver ID</param>
        /// <param name="limit">Maximum number of records to return (default: 50)</param>
        /// <returns>List of driver location history</returns>
        [HttpGet("history/{driverId}")]
        [ProducesResponseType(typeof(ApiResponse<List<DriverLocationDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetLocationHistory(Guid driverId, [FromQuery] int limit = 50)
        {
            try
            {
                var locationHistory = await _driverLocationService.GetDriverLocationHistoryAsync(driverId);
                var locationDtos = locationHistory.Select(l => new DriverLocationDto
                {
                    Id = l.Id,
                    DriverId = l.DriverId,
                    Latitude = l.Latitude,
                    Longitude = l.Longitude,
                    Timestamp = l.Timestamp
                }).ToList();

                return CreateResponse(200, "Location history retrieved successfully", locationDtos);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error retrieving location history: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets drivers near a specific location
        /// </summary>
        /// <param name="latitude">Latitude of the center point</param>
        /// <param name="longitude">Longitude of the center point</param>
        /// <param name="radiusKm">Radius in kilometers (default: 5)</param>
        /// <returns>List of nearby drivers with their current locations</returns>
        [HttpGet("nearby")]
        [ProducesResponseType(typeof(ApiResponse<List<DriverCurrentLocationDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetDriversNearLocation([FromQuery] double latitude, [FromQuery] double longitude, [FromQuery] double radiusKm = 5)
        {
            try
            {
                if (latitude < -90 || latitude > 90)
                {
                    return CreateResponse(400, "Latitude must be between -90 and 90");
                }

                if (longitude < -180 || longitude > 180)
                {
                    return CreateResponse(400, "Longitude must be between -180 and 180");
                }

                if (radiusKm <= 0)
                {
                    return CreateResponse(400, "Radius must be greater than 0");
                }

                var nearbyDrivers = await _driverLocationService.GetDriversNearLocationAsync(latitude, longitude, radiusKm);
                var nearbyLocationDtos = nearbyDrivers.Select(d => new DriverCurrentLocationDto
                {
                    DriverId = d.DriverId,
                    Latitude = d.Latitude,
                    Longitude = d.Longitude,
                    LastUpdated = DateTime.UtcNow
                }).ToList();

                return CreateResponse(200, "Nearby drivers retrieved successfully", nearbyLocationDtos);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error retrieving nearby drivers: {ex.Message}");
            }
        }
    }
}
