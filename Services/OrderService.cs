using poc_tracking.Contracts.Repositories;
using poc_tracking.Contracts.Services;
using poc_tracking.Models;

namespace poc_tracking.Services
{
    /// <summary>
    /// Service implementation for order operations
    /// </summary>
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Order> CreateOrderAsync(Guid clientId, Guid pickupLocationId, Guid dropoffLocationId, DateTime requestedAt, CancellationToken cancellationToken = default)
        {
            var orderRepository = _unitOfWork.Repository<Order>();

            // Verify client exists
            var clientRepository = _unitOfWork.Repository<Client>();
            var client = await clientRepository.GetByIdAsync(clientId, cancellationToken);
            if (client == null)
            {
                throw new InvalidOperationException("Specified client does not exist");
            }

            // Verify pickup location exists
            var locationRepository = _unitOfWork.Repository<Location>();
            var pickupLocation = await locationRepository.GetByIdAsync(pickupLocationId, cancellationToken);
            if (pickupLocation == null)
            {
                throw new InvalidOperationException("Specified pickup location does not exist");
            }

            // Verify dropoff location exists
            var dropoffLocation = await locationRepository.GetByIdAsync(dropoffLocationId, cancellationToken);
            if (dropoffLocation == null)
            {
                throw new InvalidOperationException("Specified dropoff location does not exist");
            }

            var order = new Order
            {
                Id = Guid.NewGuid(),
                ClientId = clientId,
                PickupLocationId = pickupLocationId,
                DropoffLocationId = dropoffLocationId,
                RequestedAt = requestedAt,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            await orderRepository.AddAsync(order, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return order;
        }

        public async Task<Order?> GetOrderByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var orderRepository = _unitOfWork.Repository<Order>();
            return await orderRepository.GetByIdAsync(id, cancellationToken);
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync(CancellationToken cancellationToken = default)
        {
            var orderRepository = _unitOfWork.Repository<Order>();
            return await orderRepository.GetAllAsync(cancellationToken);
        }

        public async Task<IEnumerable<Order>> GetOrdersByClientIdAsync(Guid clientId, CancellationToken cancellationToken = default)
        {
            var orderRepository = _unitOfWork.Repository<Order>();
            return await orderRepository.FindAsync(o => o.ClientId == clientId, cancellationToken);
        }

        public async Task<IEnumerable<Order>> GetOrdersByClientAsync(Guid clientId, CancellationToken cancellationToken = default)
        {
            return await GetOrdersByClientIdAsync(clientId, cancellationToken);
        }

        public async Task<IEnumerable<Order>> GetOrdersByDriverIdAsync(Guid driverId, CancellationToken cancellationToken = default)
        {
            var orderRepository = _unitOfWork.Repository<Order>();
            return await orderRepository.FindAsync(o => o.DriverId == driverId, cancellationToken);
        }

        public async Task<IEnumerable<Order>> GetOrdersByDriverAsync(Guid driverId, CancellationToken cancellationToken = default)
        {
            return await GetOrdersByDriverIdAsync(driverId, cancellationToken);
        }

        public async Task<IEnumerable<Order>> GetOrdersByStatusAsync(string status, CancellationToken cancellationToken = default)
        {
            var orderRepository = _unitOfWork.Repository<Order>();
            return await orderRepository.FindAsync(o => o.Status == status, cancellationToken);
        }

        public async Task<IEnumerable<Order>> GetActiveOrdersAsync(CancellationToken cancellationToken = default)
        {
            var orderRepository = _unitOfWork.Repository<Order>();
            return await orderRepository.FindAsync(o => o.Status != "Completed" && o.Status != "Cancelled", cancellationToken);
        }

        public async Task<Order> AssignDriverToOrderAsync(Guid orderId, Guid driverId, CancellationToken cancellationToken = default)
        {
            var orderRepository = _unitOfWork.Repository<Order>();
            var driverRepository = _unitOfWork.Repository<Driver>();

            var order = await orderRepository.GetByIdAsync(orderId, cancellationToken);
            if (order == null)
            {
                throw new InvalidOperationException("Order not found");
            }

            // Verify driver exists
            var driver = await driverRepository.GetByIdAsync(driverId, cancellationToken);
            if (driver == null)
            {
                throw new InvalidOperationException("Specified driver does not exist");
            }

            // Check if driver is already assigned to an active order
            var activeOrder = await orderRepository.FirstOrDefaultAsync(
                o => o.DriverId == driverId && o.Status != "Completed" && o.Status != "Cancelled" && o.Id != orderId, 
                cancellationToken);

            if (activeOrder != null)
            {
                throw new InvalidOperationException("Driver is already assigned to an active order");
            }

            order.DriverId = driverId;
            order.Status = "Assigned";
            order.UpdatedAt = DateTime.UtcNow;

            await orderRepository.UpdateAsync(order, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return order;
        }

        public async Task<Order> UpdateOrderStatusAsync(Guid orderId, string status, CancellationToken cancellationToken = default)
        {
            var orderRepository = _unitOfWork.Repository<Order>();

            var order = await orderRepository.GetByIdAsync(orderId, cancellationToken);
            if (order == null)
            {
                throw new InvalidOperationException("Order not found");
            }

            order.Status = status;
            order.UpdatedAt = DateTime.UtcNow;

            await orderRepository.UpdateAsync(order, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return order;
        }

        public async Task<Order> UpdateOrderAsync(Order order, CancellationToken cancellationToken = default)
        {
            var orderRepository = _unitOfWork.Repository<Order>();

            order.UpdatedAt = DateTime.UtcNow;
            await orderRepository.UpdateAsync(order, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return order;
        }

        public async Task<Order> CancelOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
        {
            return await UpdateOrderStatusAsync(orderId, "Cancelled", cancellationToken);
        }

        public async Task<Order> CompleteOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
        {
            return await UpdateOrderStatusAsync(orderId, "Completed", cancellationToken);
        }

        public async Task<Order?> AssignDriverAsync(Guid orderId, Guid driverId, CancellationToken cancellationToken = default)
        {
            var orderRepository = _unitOfWork.Repository<Order>();
            var order = await orderRepository.GetByIdAsync(orderId, cancellationToken);
            if (order == null)
            {
                return null;
            }

            order.DriverId = driverId;
            order.Status = "Assigned";
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return order;
        }

        public async Task<bool> DeleteOrderAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var orderRepository = _unitOfWork.Repository<Order>();
            var order = await orderRepository.GetByIdAsync(id, cancellationToken);
            if (order == null)
            {
                return false;
            }

            await orderRepository.RemoveByIdAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
