using poc_tracking.Contracts.Repositories;
using poc_tracking.Contracts.Services;
using poc_tracking.Models;

namespace poc_tracking.Services
{
    /// <summary>
    /// Service implementation for driver location operations
    /// </summary>
    public class DriverLocationService : IDriverLocationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DriverLocationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DriverCurrentLocation> UpdateDriverLocationAsync(Guid driverId, double latitude, double longitude, CancellationToken cancellationToken = default)
        {
            var driverCurrentLocationRepository = _unitOfWork.Repository<DriverCurrentLocation>();
            var driverLocationRepository = _unitOfWork.Repository<DriverLocation>();

            // Verify driver exists
            var driverRepository = _unitOfWork.Repository<Driver>();
            var driver = await driverRepository.GetByIdAsync(driverId, cancellationToken);
            if (driver == null)
            {
                throw new InvalidOperationException("Specified driver does not exist");
            }

            // Update or create current location
            var currentLocation = await driverCurrentLocationRepository.FirstOrDefaultAsync(dcl => dcl.DriverId == driverId, cancellationToken);
            
            if (currentLocation == null)
            {
                currentLocation = new DriverCurrentLocation
                {
                    DriverId = driverId,
                    Latitude = latitude,
                    Longitude = longitude,
                    LastUpdated = DateTime.UtcNow
                };
                await driverCurrentLocationRepository.AddAsync(currentLocation, cancellationToken);
            }
            else
            {
                currentLocation.Latitude = latitude;
                currentLocation.Longitude = longitude;
                currentLocation.LastUpdated = DateTime.UtcNow;
                await driverCurrentLocationRepository.UpdateAsync(currentLocation, cancellationToken);
            }

            // Add to location history
            var locationHistory = new DriverLocation
            {
                Id = Guid.NewGuid(),
                DriverId = driverId,
                Latitude = latitude,
                Longitude = longitude,
                Timestamp = DateTime.UtcNow
            };
            await driverLocationRepository.AddAsync(locationHistory, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return currentLocation;
        }

        public async Task<DriverCurrentLocation> UpdateDriverCurrentLocationAsync(Guid driverId, double latitude, double longitude, CancellationToken cancellationToken = default)
        {
            return await UpdateDriverLocationAsync(driverId, latitude, longitude, cancellationToken);
        }

        public async Task<DriverCurrentLocation?> GetDriverCurrentLocationAsync(Guid driverId, CancellationToken cancellationToken = default)
        {
            var driverCurrentLocationRepository = _unitOfWork.Repository<DriverCurrentLocation>();
            return await driverCurrentLocationRepository.FirstOrDefaultAsync(dcl => dcl.DriverId == driverId, cancellationToken);
        }

        public async Task<DriverLocation?> GetLatestDriverLocationAsync(Guid driverId, CancellationToken cancellationToken = default)
        {
            var driverLocationRepository = _unitOfWork.Repository<DriverLocation>();
            var locations = await driverLocationRepository.FindAsync(dl => dl.DriverId == driverId, cancellationToken);
            return locations.OrderByDescending(dl => dl.Timestamp).FirstOrDefault();
        }

        public async Task<IEnumerable<DriverLocation>> GetDriverLocationHistoryAsync(Guid driverId, CancellationToken cancellationToken = default)
        {
            var driverLocationRepository = _unitOfWork.Repository<DriverLocation>();
            return await driverLocationRepository.FindAsync(dl => dl.DriverId == driverId, cancellationToken);
        }

        public async Task<IEnumerable<DriverLocation>> GetDriverLocationHistoryAsync(Guid driverId, DateTime startTime, DateTime endTime, CancellationToken cancellationToken = default)
        {
            var driverLocationRepository = _unitOfWork.Repository<DriverLocation>();
            return await driverLocationRepository.FindAsync(
                dl => dl.DriverId == driverId && dl.Timestamp >= startTime && dl.Timestamp <= endTime, 
                cancellationToken);
        }

        public async Task<IEnumerable<DriverCurrentLocation>> GetDriversNearLocationAsync(double latitude, double longitude, double radiusKm, CancellationToken cancellationToken = default)
        {
            var driverCurrentLocationRepository = _unitOfWork.Repository<DriverCurrentLocation>();
            var allLocations = await driverCurrentLocationRepository.GetAllAsync(cancellationToken);
            
            return allLocations.Where(dcl => CalculateDistance(latitude, longitude, dcl.Latitude, dcl.Longitude) <= radiusKm);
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

        public async Task<int> CleanupOldLocationHistoryAsync(int daysToKeep, CancellationToken cancellationToken = default)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-daysToKeep);
            var driverLocationRepository = _unitOfWork.Repository<DriverLocation>();
            
            var oldLocations = await driverLocationRepository.FindAsync(dl => dl.Timestamp < cutoffDate, cancellationToken);
            var count = oldLocations.Count();
            
            foreach (var location in oldLocations)
            {
                await driverLocationRepository.RemoveAsync(location, cancellationToken);
            }
            
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return count;
        }

        private static double ToRadians(double degrees)
        {
            return degrees * (Math.PI / 180);
        }
    }
}
