using Microsoft.EntityFrameworkCore;
using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Data;
using poc_tracking.Models;

namespace poc_tracking.Repositories
{
    /// <summary>
    /// Repository implementation for Order entities
    /// </summary>
    public class OrderRepository : BaseRepository<Order>, IOrderRepository
    {
        public OrderRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Order>> GetByClientIdAsync(Guid clientId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.Where(o => o.ClientId == clientId).ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Order>> GetByDriverIdAsync(Guid driverId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.Where(o => o.DriverId == driverId).ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Order>> GetByStatusAsync(string status, CancellationToken cancellationToken = default)
        {
            return await _dbSet.Where(o => o.Status == status).ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Order>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(o => o.RequestedAt >= startDate && o.RequestedAt <= endDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Order>> GetActiveOrdersAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(o => o.Status != "Completed" && o.Status != "Cancelled")
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Order>> GetOrdersNearLocationAsync(double latitude, double longitude, double radiusKm, CancellationToken cancellationToken = default)
        {
            // This is a simplified implementation. In a real scenario, you might want to use
            // PostGIS or a more sophisticated geospatial query
            var orders = await _dbSet
                .Include(o => o.PickupLocation)
                .Include(o => o.DropoffLocation)
                .ToListAsync(cancellationToken);

            return orders.Where(o => 
                CalculateDistance(latitude, longitude, o.PickupLocation.Latitude, o.PickupLocation.Longitude) <= radiusKm ||
                CalculateDistance(latitude, longitude, o.DropoffLocation.Latitude, o.DropoffLocation.Longitude) <= radiusKm
            );
        }

        private static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371; // Earth's radius in kilometers

            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c;
        }

        private static double ToRadians(double degrees)
        {
            return degrees * (Math.PI / 180);
        }
    }
}
