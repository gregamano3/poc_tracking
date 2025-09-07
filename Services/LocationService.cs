using poc_tracking.Contracts.Repositories;
using poc_tracking.Contracts.Services;
using poc_tracking.Models;

namespace poc_tracking.Services
{
    /// <summary>
    /// Service implementation for location operations
    /// </summary>
    public class LocationService : ILocationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LocationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Location> CreateLocationAsync(string address, double latitude, double longitude, CancellationToken cancellationToken = default)
        {
            var locationRepository = _unitOfWork.Repository<Location>();

            var location = new Location
            {
                Id = Guid.NewGuid(),
                Address = address,
                Latitude = latitude,
                Longitude = longitude,
                CreatedAt = DateTime.UtcNow
            };

            await locationRepository.AddAsync(location, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return location;
        }

        public async Task<Location?> GetLocationByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var locationRepository = _unitOfWork.Repository<Location>();
            return await locationRepository.GetByIdAsync(id, cancellationToken);
        }

        public async Task<IEnumerable<Location>> GetAllLocationsAsync(CancellationToken cancellationToken = default)
        {
            var locationRepository = _unitOfWork.Repository<Location>();
            return await locationRepository.GetAllAsync(cancellationToken);
        }

        public async Task<IEnumerable<Location>> GetLocationsNearAsync(double latitude, double longitude, double radiusKm, CancellationToken cancellationToken = default)
        {
            var locationRepository = _unitOfWork.Repository<Location>();
            var allLocations = await locationRepository.GetAllAsync(cancellationToken);
            
            return allLocations.Where(l => CalculateDistance(latitude, longitude, l.Latitude, l.Longitude) <= radiusKm);
        }

        public async Task<Location> UpdateLocationAsync(Location location, CancellationToken cancellationToken = default)
        {
            var locationRepository = _unitOfWork.Repository<Location>();

            location.UpdatedAt = DateTime.UtcNow;
            await locationRepository.UpdateAsync(location, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return location;
        }

        public async Task DeleteLocationAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var locationRepository = _unitOfWork.Repository<Location>();
            await locationRepository.RemoveByIdAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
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
