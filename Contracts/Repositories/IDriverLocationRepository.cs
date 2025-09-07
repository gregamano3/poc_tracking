using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Models;

namespace poc_tracking.Contracts.Repositories
{
    /// <summary>
    /// Repository interface for DriverLocation entities
    /// </summary>
    public interface IDriverLocationRepository : IRepository<DriverLocation>, IReadOnlyRepository<DriverLocation>, ISpecificationRepository<DriverLocation>
    {
        /// <summary>
        /// Gets location history for a driver
        /// </summary>
        /// <param name="driverId">The driver ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of driver locations ordered by timestamp</returns>
        Task<IEnumerable<DriverLocation>> GetDriverLocationHistoryAsync(Guid driverId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets location history for a driver within a time range
        /// </summary>
        /// <param name="driverId">The driver ID</param>
        /// <param name="startTime">The start time</param>
        /// <param name="endTime">The end time</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of driver locations within the time range</returns>
        Task<IEnumerable<DriverLocation>> GetDriverLocationHistoryAsync(Guid driverId, DateTime startTime, DateTime endTime, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the latest location for a driver
        /// </summary>
        /// <param name="driverId">The driver ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The latest driver location or null</returns>
        Task<DriverLocation?> GetLatestLocationAsync(Guid driverId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets drivers within a radius of a location
        /// </summary>
        /// <param name="latitude">The center latitude</param>
        /// <param name="longitude">The center longitude</param>
        /// <param name="radiusKm">The radius in kilometers</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of driver locations within the radius</returns>
        Task<IEnumerable<DriverLocation>> GetDriversNearLocationAsync(double latitude, double longitude, double radiusKm, CancellationToken cancellationToken = default);
    }
}
