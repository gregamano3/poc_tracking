using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Models;

namespace poc_tracking.Contracts.Services
{
    /// <summary>
    /// Service interface for location operations
    /// </summary>
    public interface ILocationService : IService
    {
        /// <summary>
        /// Creates a new location
        /// </summary>
        /// <param name="address">The location address</param>
        /// <param name="latitude">The latitude</param>
        /// <param name="longitude">The longitude</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The created location</returns>
        Task<Location> CreateLocationAsync(string address, double latitude, double longitude, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets a location by ID
        /// </summary>
        /// <param name="id">The location ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The location if found, null otherwise</returns>
        Task<Location?> GetLocationByIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all locations
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of all locations</returns>
        Task<IEnumerable<Location>> GetAllLocationsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets locations near a specific point
        /// </summary>
        /// <param name="latitude">The center latitude</param>
        /// <param name="longitude">The center longitude</param>
        /// <param name="radiusKm">The radius in kilometers</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of locations within the radius</returns>
        Task<IEnumerable<Location>> GetLocationsNearAsync(double latitude, double longitude, double radiusKm, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates a location
        /// </summary>
        /// <param name="location">The location to update</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The updated location</returns>
        Task<Location> UpdateLocationAsync(Location location, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a location
        /// </summary>
        /// <param name="id">The location ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        Task DeleteLocationAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Calculates the distance between two locations
        /// </summary>
        /// <param name="lat1">First location latitude</param>
        /// <param name="lon1">First location longitude</param>
        /// <param name="lat2">Second location latitude</param>
        /// <param name="lon2">Second location longitude</param>
        /// <returns>Distance in kilometers</returns>
        double CalculateDistance(double lat1, double lon1, double lat2, double lon2);
    }
}
