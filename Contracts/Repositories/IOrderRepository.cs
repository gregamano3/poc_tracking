using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Models;

namespace poc_tracking.Contracts.Repositories
{
    /// <summary>
    /// Repository interface for Order entities
    /// </summary>
    public interface IOrderRepository : IRepository<Order>, IReadOnlyRepository<Order>, ISpecificationRepository<Order>
    {
        /// <summary>
        /// Gets orders by client ID
        /// </summary>
        /// <param name="clientId">The client ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of orders for the client</returns>
        Task<IEnumerable<Order>> GetByClientIdAsync(Guid clientId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets orders by driver ID
        /// </summary>
        /// <param name="driverId">The driver ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of orders for the driver</returns>
        Task<IEnumerable<Order>> GetByDriverIdAsync(Guid driverId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets orders by status
        /// </summary>
        /// <param name="status">The order status</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of orders with the specified status</returns>
        Task<IEnumerable<Order>> GetByStatusAsync(string status, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets orders within a date range
        /// </summary>
        /// <param name="startDate">The start date</param>
        /// <param name="endDate">The end date</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of orders within the date range</returns>
        Task<IEnumerable<Order>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets active orders (not completed or cancelled)
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of active orders</returns>
        Task<IEnumerable<Order>> GetActiveOrdersAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets orders near a location
        /// </summary>
        /// <param name="latitude">The latitude</param>
        /// <param name="longitude">The longitude</param>
        /// <param name="radiusKm">The radius in kilometers</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of orders near the location</returns>
        Task<IEnumerable<Order>> GetOrdersNearLocationAsync(double latitude, double longitude, double radiusKm, CancellationToken cancellationToken = default);
    }
}
