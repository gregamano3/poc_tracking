using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using poc_tracking.Models.DTOs;
using poc_tracking.Models.Responses;
using poc_tracking.Models;
using poc_tracking.Contracts.Services;

namespace poc_tracking.Controllers
{
    /// <summary>
    /// Controller for managing locations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LocationsController : BaseController
    {
        private readonly ILocationService _locationService;

        public LocationsController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        /// <summary>
        /// Gets all locations
        /// </summary>
        /// <returns>List of all locations</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<LocationDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetLocations()
        {
            try
            {
                var locations = await _locationService.GetAllLocationsAsync();
                var locationDtos = locations.Select(l => new LocationDto
                {
                    Id = l.Id,
                    Address = l.Address,
                    Latitude = l.Latitude,
                    Longitude = l.Longitude,
                    CreatedAt = l.CreatedAt,
                    UpdatedAt = l.UpdatedAt,
                    CreatedBy = l.CreatedBy,
                    UpdatedBy = l.UpdatedBy
                }).ToList();

                return CreateResponse(200, "Locations retrieved successfully", locationDtos);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error retrieving locations: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets a specific location by ID
        /// </summary>
        /// <param name="id">The location ID</param>
        /// <returns>The location if found</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<LocationDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetLocation(Guid id)
        {
            try
            {
                var location = await _locationService.GetLocationByIdAsync(id);
                if (location == null)
                {
                    return CreateResponse(404, "Location not found");
                }

                var locationDto = new LocationDto
                {
                    Id = location.Id,
                    Address = location.Address,
                    Latitude = location.Latitude,
                    Longitude = location.Longitude,
                    CreatedAt = location.CreatedAt,
                    UpdatedAt = location.UpdatedAt,
                    CreatedBy = location.CreatedBy,
                    UpdatedBy = location.UpdatedBy
                };

                return CreateResponse(200, "Location retrieved successfully", locationDto);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error retrieving location: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets locations near a specific point
        /// </summary>
        /// <param name="latitude">Latitude of the center point</param>
        /// <param name="longitude">Longitude of the center point</param>
        /// <param name="radiusKm">Radius in kilometers (default: 10)</param>
        /// <returns>List of nearby locations</returns>
        [HttpGet("near")]
        [ProducesResponseType(typeof(ApiResponse<List<LocationDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetLocationsNear([FromQuery] double latitude, [FromQuery] double longitude, [FromQuery] double radiusKm = 10)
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

                var locations = await _locationService.GetLocationsNearAsync(latitude, longitude, radiusKm);
                var locationDtos = locations.Select(l => new LocationDto
                {
                    Id = l.Id,
                    Address = l.Address,
                    Latitude = l.Latitude,
                    Longitude = l.Longitude,
                    CreatedAt = l.CreatedAt,
                    UpdatedAt = l.UpdatedAt,
                    CreatedBy = l.CreatedBy,
                    UpdatedBy = l.UpdatedBy
                }).ToList();

                return CreateResponse(200, "Nearby locations retrieved successfully", locationDtos);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error retrieving nearby locations: {ex.Message}");
            }
        }

        /// <summary>
        /// Creates a new location
        /// </summary>
        /// <param name="createLocationDto">The location creation data</param>
        /// <returns>The created location</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<LocationDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> CreateLocation([FromBody] CreateLocationDto createLocationDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return CreateResponse(400, "Invalid location data");
                }

                var location = await _locationService.CreateLocationAsync(
                    createLocationDto.Address,
                    createLocationDto.Latitude,
                    createLocationDto.Longitude);

                var locationDto = new LocationDto
                {
                    Id = location.Id,
                    Address = location.Address,
                    Latitude = location.Latitude,
                    Longitude = location.Longitude,
                    CreatedAt = location.CreatedAt,
                    UpdatedAt = location.UpdatedAt,
                    CreatedBy = location.CreatedBy,
                    UpdatedBy = location.UpdatedBy
                };

                return CreateResponse(201, "Location created successfully", locationDto);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error creating location: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates an existing location
        /// </summary>
        /// <param name="id">The location ID</param>
        /// <param name="updateLocationDto">The location update data</param>
        /// <returns>The updated location</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<LocationDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> UpdateLocation(Guid id, [FromBody] UpdateLocationDto updateLocationDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return CreateResponse(400, "Invalid location data");
                }

                var location = await _locationService.GetLocationByIdAsync(id);
                if (location == null)
                {
                    return CreateResponse(404, "Location not found");
                }

                location.Address = updateLocationDto.Address;
                location.Latitude = updateLocationDto.Latitude;
                location.Longitude = updateLocationDto.Longitude;
                location.UpdatedAt = DateTime.UtcNow;

                var updatedLocation = await _locationService.UpdateLocationAsync(location);

                var locationDto = new LocationDto
                {
                    Id = updatedLocation.Id,
                    Address = updatedLocation.Address,
                    Latitude = updatedLocation.Latitude,
                    Longitude = updatedLocation.Longitude,
                    CreatedAt = updatedLocation.CreatedAt,
                    UpdatedAt = updatedLocation.UpdatedAt,
                    CreatedBy = updatedLocation.CreatedBy,
                    UpdatedBy = updatedLocation.UpdatedBy
                };

                return CreateResponse(200, "Location updated successfully", locationDto);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error updating location: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes a location
        /// </summary>
        /// <param name="id">The location ID</param>
        /// <returns>Success message</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> DeleteLocation(Guid id)
        {
            try
            {
                var location = await _locationService.GetLocationByIdAsync(id);
                if (location == null)
                {
                    return CreateResponse(404, "Location not found");
                }

                await _locationService.DeleteLocationAsync(id);

                return CreateResponse(200, "Location deleted successfully");
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error deleting location: {ex.Message}");
            }
        }
    }
}
