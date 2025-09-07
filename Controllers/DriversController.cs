using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using poc_tracking.Models.DTOs;
using poc_tracking.Models.Responses;
using poc_tracking.Models;
using poc_tracking.Contracts.Services;

namespace poc_tracking.Controllers
{
    /// <summary>
    /// Controller for managing drivers
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DriversController : BaseController
    {
        private readonly IDriverService _driverService;

        public DriversController(IDriverService driverService)
        {
            _driverService = driverService;
        }

        /// <summary>
        /// Gets all drivers
        /// </summary>
        /// <returns>List of all drivers</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<DriverDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetDrivers()
        {
            try
            {
                var drivers = await _driverService.GetAllDriversAsync();
                var driverDtos = drivers.Select(d => new DriverDto
                {
                    Id = d.Id,
                    UserId = d.UserId,
                    LicenseNumber = d.LicenseNumber,
                    PhoneNumber = d.PhoneNumber,
                    CreatedAt = d.CreatedAt,
                    UpdatedAt = d.UpdatedAt,
                    CreatedBy = d.CreatedBy,
                    UpdatedBy = d.UpdatedBy
                }).ToList();

                return CreateResponse(200, "Drivers retrieved successfully", driverDtos);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error retrieving drivers: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets a specific driver by ID
        /// </summary>
        /// <param name="id">The driver ID</param>
        /// <returns>The driver if found</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<DriverDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetDriver(Guid id)
        {
            try
            {
                var driver = await _driverService.GetDriverByIdAsync(id);
                if (driver == null)
                {
                    return CreateResponse(404, "Driver not found");
                }

                var driverDto = new DriverDto
                {
                    Id = driver.Id,
                    UserId = driver.UserId,
                    LicenseNumber = driver.LicenseNumber,
                    PhoneNumber = driver.PhoneNumber,
                    CreatedAt = driver.CreatedAt,
                    UpdatedAt = driver.UpdatedAt,
                    CreatedBy = driver.CreatedBy,
                    UpdatedBy = driver.UpdatedBy
                };

                return CreateResponse(200, "Driver retrieved successfully", driverDto);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error retrieving driver: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets drivers by user ID
        /// </summary>
        /// <param name="userId">The user ID</param>
        /// <returns>List of drivers for the user</returns>
        [HttpGet("user/{userId}")]
        [ProducesResponseType(typeof(ApiResponse<List<DriverDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetDriversByUser(Guid userId)
        {
            try
            {
                var drivers = await _driverService.GetDriversByUserAsync(userId);
                var driverDtos = drivers.Select(d => new DriverDto
                {
                    Id = d.Id,
                    UserId = d.UserId,
                    LicenseNumber = d.LicenseNumber,
                    PhoneNumber = d.PhoneNumber,
                    CreatedAt = d.CreatedAt,
                    UpdatedAt = d.UpdatedAt,
                    CreatedBy = d.CreatedBy,
                    UpdatedBy = d.UpdatedBy
                }).ToList();

                return CreateResponse(200, "User drivers retrieved successfully", driverDtos);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error retrieving user drivers: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets available drivers
        /// </summary>
        /// <returns>List of available drivers</returns>
        [HttpGet("available")]
        [ProducesResponseType(typeof(ApiResponse<List<DriverDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetAvailableDrivers()
        {
            try
            {
                var drivers = await _driverService.GetAvailableDriversAsync();
                var driverDtos = drivers.Select(d => new DriverDto
                {
                    Id = d.Id,
                    UserId = d.UserId,
                    LicenseNumber = d.LicenseNumber,
                    PhoneNumber = d.PhoneNumber,
                    CreatedAt = d.CreatedAt,
                    UpdatedAt = d.UpdatedAt,
                    CreatedBy = d.CreatedBy,
                    UpdatedBy = d.UpdatedBy
                }).ToList();

                return CreateResponse(200, "Available drivers retrieved successfully", driverDtos);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error retrieving available drivers: {ex.Message}");
            }
        }

        /// <summary>
        /// Creates a new driver
        /// </summary>
        /// <param name="createDriverDto">The driver creation data</param>
        /// <returns>The created driver</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<DriverDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> CreateDriver([FromBody] CreateDriverDto createDriverDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return CreateResponse(400, "Invalid driver data");
                }

                var driver = await _driverService.CreateDriverAsync(
                    createDriverDto.UserId,
                    createDriverDto.LicenseNumber,
                    createDriverDto.PhoneNumber);

                var driverDto = new DriverDto
                {
                    Id = driver.Id,
                    UserId = driver.UserId,
                    LicenseNumber = driver.LicenseNumber,
                    PhoneNumber = driver.PhoneNumber,
                    CreatedAt = driver.CreatedAt,
                    UpdatedAt = driver.UpdatedAt,
                    CreatedBy = driver.CreatedBy,
                    UpdatedBy = driver.UpdatedBy
                };

                return CreateResponse(201, "Driver created successfully", driverDto);
            }
            catch (InvalidOperationException ex)
            {
                return CreateResponse(400, ex.Message);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error creating driver: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates an existing driver
        /// </summary>
        /// <param name="id">The driver ID</param>
        /// <param name="updateDriverDto">The driver update data</param>
        /// <returns>The updated driver</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<DriverDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> UpdateDriver(Guid id, [FromBody] UpdateDriverDto updateDriverDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return CreateResponse(400, "Invalid driver data");
                }

                var driver = await _driverService.GetDriverByIdAsync(id);
                if (driver == null)
                {
                    return CreateResponse(404, "Driver not found");
                }

                driver.LicenseNumber = updateDriverDto.LicenseNumber;
                driver.PhoneNumber = updateDriverDto.PhoneNumber;
                driver.UpdatedAt = DateTime.UtcNow;

                var updatedDriver = await _driverService.UpdateDriverAsync(driver);
                if (updatedDriver == null)
                {
                    return CreateResponse(404, "Driver not found");
                }

                var driverDto = new DriverDto
                {
                    Id = updatedDriver.Id,
                    UserId = updatedDriver.UserId,
                    LicenseNumber = updatedDriver.LicenseNumber,
                    PhoneNumber = updatedDriver.PhoneNumber,
                    CreatedAt = updatedDriver.CreatedAt,
                    UpdatedAt = updatedDriver.UpdatedAt,
                    CreatedBy = updatedDriver.CreatedBy,
                    UpdatedBy = updatedDriver.UpdatedBy
                };

                return CreateResponse(200, "Driver updated successfully", driverDto);
            }
            catch (InvalidOperationException ex)
            {
                return CreateResponse(400, ex.Message);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error updating driver: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes a driver
        /// </summary>
        /// <param name="id">The driver ID</param>
        /// <returns>Success message</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> DeleteDriver(Guid id)
        {
            try
            {
                await _driverService.DeleteDriverAsync(id);

                return CreateResponse(200, "Driver deleted successfully");
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error deleting driver: {ex.Message}");
            }
        }

        /// <summary>
        /// Checks if a license number is available
        /// </summary>
        /// <param name="licenseNumber">The license number to check</param>
        /// <param name="excludeId">Optional driver ID to exclude from check</param>
        /// <returns>Availability status</returns>
        [HttpGet("check-license/{licenseNumber}")]
        [ProducesResponseType(typeof(ApiResponse<object>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> CheckLicenseAvailability(string licenseNumber, [FromQuery] Guid? excludeId = null)
        {
            try
            {
                var isAvailable = await _driverService.IsLicenseNumberAvailableAsync(licenseNumber, excludeId);

                var result = new { IsAvailable = isAvailable, LicenseNumber = licenseNumber };
                return CreateResponse(200, isAvailable ? "License number is available" : "License number is not available", result);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error checking license availability: {ex.Message}");
            }
        }
    }
}
