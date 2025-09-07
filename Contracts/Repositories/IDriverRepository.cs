using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Models;

namespace poc_tracking.Contracts.Repositories
{
    /// <summary>
    /// Repository interface for Driver entities
    /// </summary>
    public interface IDriverRepository : IRepository<Driver>, IReadOnlyRepository<Driver>, ISpecificationRepository<Driver>
    {
        /// <summary>
        /// Gets a driver by license number
        /// </summary>
        /// <param name="licenseNumber">The license number</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The driver if found, null otherwise</returns>
        Task<Driver?> GetByLicenseNumberAsync(string licenseNumber, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets drivers by user ID
        /// </summary>
        /// <param name="userId">The user ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of drivers belonging to the user</returns>
        Task<IEnumerable<Driver>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets available drivers (not assigned to active orders)
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of available drivers</returns>
        Task<IEnumerable<Driver>> GetAvailableDriversAsync(CancellationToken cancellationToken = default);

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
