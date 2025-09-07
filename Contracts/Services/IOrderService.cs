using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Models;

namespace poc_tracking.Contracts.Services
{
    /// <summary>
    /// Service interface for order operations
    /// </summary>
    public interface IOrderService : IService
    {
        /// <summary>
        /// Creates a new order
        /// </summary>
        /// <param name="clientId">The client ID</param>
        /// <param name="pickupLocationId">The pickup location ID</param>
        /// <param name="dropoffLocationId">The dropoff location ID</param>
        /// <param name="requestedAt">When the order was requested</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The created order</returns>
        Task<Order> CreateOrderAsync(Guid clientId, Guid pickupLocationId, Guid dropoffLocationId, DateTime requestedAt, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets an order by ID
        /// </summary>
        /// <param name="id">The order ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The order if found, null otherwise</returns>
        Task<Order?> GetOrderByIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all orders
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of all orders</returns>
        Task<IEnumerable<Order>> GetAllOrdersAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets orders by client ID
        /// </summary>
        /// <param name="clientId">The client ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of orders for the client</returns>
        Task<IEnumerable<Order>> GetOrdersByClientAsync(Guid clientId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets orders by driver ID
        /// </summary>
        /// <param name="driverId">The driver ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of orders for the driver</returns>
        Task<IEnumerable<Order>> GetOrdersByDriverAsync(Guid driverId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets orders by status
        /// </summary>
        /// <param name="status">The order status</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of orders with the specified status</returns>
        Task<IEnumerable<Order>> GetOrdersByStatusAsync(string status, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets active orders (not completed or cancelled)
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of active orders</returns>
        Task<IEnumerable<Order>> GetActiveOrdersAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Assigns a driver to an order
        /// </summary>
        /// <param name="orderId">The order ID</param>
        /// <param name="driverId">The driver ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The updated order</returns>
        Task<Order> AssignDriverToOrderAsync(Guid orderId, Guid driverId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates the order status
        /// </summary>
        /// <param name="orderId">The order ID</param>
        /// <param name="status">The new status</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The updated order</returns>
        Task<Order> UpdateOrderStatusAsync(Guid orderId, string status, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates an order
        /// </summary>
        /// <param name="order">The order to update</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The updated order</returns>
        Task<Order> UpdateOrderAsync(Order order, CancellationToken cancellationToken = default);

        /// <summary>
        /// Cancels an order
        /// </summary>
        /// <param name="orderId">The order ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The updated order</returns>
        Task<Order> CancelOrderAsync(Guid orderId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Completes an order
        /// </summary>
        /// <param name="orderId">The order ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The updated order</returns>
        Task<Order> CompleteOrderAsync(Guid orderId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Assigns a driver to an order
        /// </summary>
        /// <param name="orderId">The order ID</param>
        /// <param name="driverId">The driver ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The updated order if found, null otherwise</returns>
        Task<Order?> AssignDriverAsync(Guid orderId, Guid driverId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes an order
        /// </summary>
        /// <param name="id">The order ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if deleted, false if not found</returns>
        Task<bool> DeleteOrderAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
