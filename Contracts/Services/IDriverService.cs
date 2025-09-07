using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Models;

namespace poc_tracking.Contracts.Services
{
    /// <summary>
    /// Service interface for driver operations
    /// </summary>
    public interface IDriverService : IService
    {
        /// <summary>
        /// Creates a new driver
        /// </summary>
        /// <param name="userId">The user ID</param>
        /// <param name="licenseNumber">The driver's license number</param>
        /// <param name="phoneNumber">The driver's phone number</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The created driver</returns>
        Task<Driver> CreateDriverAsync(Guid userId, string licenseNumber, string phoneNumber, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets a driver by ID
        /// </summary>
        /// <param name="id">The driver ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The driver if found, null otherwise</returns>
        Task<Driver?> GetDriverByIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all drivers
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of all drivers</returns>
        Task<IEnumerable<Driver>> GetAllDriversAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets a driver by license number
        /// </summary>
        /// <param name="licenseNumber">The license number</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The driver if found, null otherwise</returns>
        Task<Driver?> GetDriverByLicenseNumberAsync(string licenseNumber, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets drivers by user ID
        /// </summary>
        /// <param name="userId">The user ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of drivers belonging to the user</returns>
        Task<IEnumerable<Driver>> GetDriversByUserAsync(Guid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets available drivers (not assigned to active orders)
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of available drivers</returns>
        Task<IEnumerable<Driver>> GetAvailableDriversAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates a driver
        /// </summary>
        /// <param name="driver">The driver to update</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The updated driver</returns>
        Task<Driver> UpdateDriverAsync(Driver driver, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a driver
        /// </summary>
        /// <param name="id">The driver ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        Task DeleteDriverAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks if a license number is available
        /// </summary>
        /// <param name="licenseNumber">The license number to check</param>
        /// <param name="excludeId">Optional ID to exclude from the check</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if the license number is available, false otherwise</returns>
        Task<bool> IsLicenseNumberAvailableAsync(string licenseNumber, Guid? excludeId = null, CancellationToken cancellationToken = default);
    }
}
