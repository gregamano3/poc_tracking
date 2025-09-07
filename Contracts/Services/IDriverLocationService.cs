using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Models;

namespace poc_tracking.Contracts.Services
{
    /// <summary>
    /// Service interface for driver location operations
    /// </summary>
    public interface IDriverLocationService : IService
    {
        /// <summary>
        /// Updates a driver's current location
        /// </summary>
        /// <param name="driverId">The driver ID</param>
        /// <param name="latitude">The latitude</param>
        /// <param name="longitude">The longitude</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The updated current location</returns>
        Task<DriverCurrentLocation> UpdateDriverLocationAsync(Guid driverId, double latitude, double longitude, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets a driver's current location
        /// </summary>
        /// <param name="driverId">The driver ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The current location if found, null otherwise</returns>
        Task<DriverCurrentLocation?> GetDriverCurrentLocationAsync(Guid driverId, CancellationToken cancellationToken = default);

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
        /// Gets drivers within a radius of a location
        /// </summary>
        /// <param name="latitude">The center latitude</param>
        /// <param name="longitude">The center longitude</param>
        /// <param name="radiusKm">The radius in kilometers</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of drivers within the radius</returns>
        Task<IEnumerable<DriverCurrentLocation>> GetDriversNearLocationAsync(double latitude, double longitude, double radiusKm, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the latest location for a driver
        /// </summary>
        /// <param name="driverId">The driver ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The latest driver location or null</returns>
        Task<DriverLocation?> GetLatestDriverLocationAsync(Guid driverId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Cleans up old location history data
        /// </summary>
        /// <param name="olderThanDays">Delete locations older than this many days</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Number of records deleted</returns>
        Task<int> CleanupOldLocationHistoryAsync(int olderThanDays = 30, CancellationToken cancellationToken = default);
    }
}
