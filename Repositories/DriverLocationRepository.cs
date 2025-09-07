using Microsoft.EntityFrameworkCore;
using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Data;
using poc_tracking.Models;

namespace poc_tracking.Repositories
{
    /// <summary>
    /// Repository implementation for DriverLocation entities
    /// </summary>
    public class DriverLocationRepository : BaseRepository<DriverLocation>, IDriverLocationRepository
    {
        public DriverLocationRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<DriverLocation>> GetDriverLocationHistoryAsync(Guid driverId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(dl => dl.DriverId == driverId)
                .OrderBy(dl => dl.Timestamp)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<DriverLocation>> GetDriverLocationHistoryAsync(Guid driverId, DateTime startTime, DateTime endTime, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(dl => dl.DriverId == driverId && dl.Timestamp >= startTime && dl.Timestamp <= endTime)
                .OrderBy(dl => dl.Timestamp)
                .ToListAsync(cancellationToken);
        }

        public async Task<DriverLocation?> GetLatestLocationAsync(Guid driverId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(dl => dl.DriverId == driverId)
                .OrderByDescending(dl => dl.Timestamp)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<IEnumerable<DriverLocation>> GetDriversNearLocationAsync(double latitude, double longitude, double radiusKm, CancellationToken cancellationToken = default)
        {
            // This is a simplified implementation. In a real scenario, you might want to use
            // PostGIS or a more sophisticated geospatial query
            var locations = await _dbSet
                .Include(dl => dl.Driver)
                .ToListAsync(cancellationToken);

            return locations.Where(dl => 
                CalculateDistance(latitude, longitude, dl.Latitude, dl.Longitude) <= radiusKm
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
