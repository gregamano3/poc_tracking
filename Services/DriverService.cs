using poc_tracking.Contracts.Repositories;
using poc_tracking.Contracts.Services;
using poc_tracking.Models;

namespace poc_tracking.Services
{
    /// <summary>
    /// Service implementation for driver operations
    /// </summary>
    public class DriverService : IDriverService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DriverService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Driver> CreateDriverAsync(Guid userId, string licenseNumber, string phoneNumber, CancellationToken cancellationToken = default)
        {
            var driverRepository = _unitOfWork.Repository<Driver>();

            // Check if user exists
            var userRepository = _unitOfWork.Repository<User>();
            var user = await userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
            {
                throw new InvalidOperationException("Specified user does not exist");
            }

            // Check if license number already exists
            if (await driverRepository.AnyAsync(d => d.LicenseNumber == licenseNumber, cancellationToken))
            {
                throw new InvalidOperationException("A driver with this license number already exists");
            }

            var driver = new Driver
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                LicenseNumber = licenseNumber,
                PhoneNumber = phoneNumber,
                CreatedAt = DateTime.UtcNow
            };

            await driverRepository.AddAsync(driver, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return driver;
        }

        public async Task<Driver?> GetDriverByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var driverRepository = _unitOfWork.Repository<Driver>();
            return await driverRepository.GetByIdAsync(id, cancellationToken);
        }

        public async Task<IEnumerable<Driver>> GetAllDriversAsync(CancellationToken cancellationToken = default)
        {
            var driverRepository = _unitOfWork.Repository<Driver>();
            return await driverRepository.GetAllAsync(cancellationToken);
        }

        public async Task<Driver?> GetDriverByLicenseNumberAsync(string licenseNumber, CancellationToken cancellationToken = default)
        {
            var driverRepository = _unitOfWork.Repository<Driver>();
            return await driverRepository.FirstOrDefaultAsync(d => d.LicenseNumber == licenseNumber, cancellationToken);
        }

        public async Task<IEnumerable<Driver>> GetDriversByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var driverRepository = _unitOfWork.Repository<Driver>();
            return await driverRepository.FindAsync(d => d.UserId == userId, cancellationToken);
        }

        public async Task<IEnumerable<Driver>> GetDriversByUserAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await GetDriversByUserIdAsync(userId, cancellationToken);
        }

        public async Task<IEnumerable<Driver>> GetAvailableDriversAsync(CancellationToken cancellationToken = default)
        {
            var driverRepository = _unitOfWork.Repository<Driver>();
            var orderRepository = _unitOfWork.Repository<Order>();

            var activeOrderDriverIds = await orderRepository.FindAsync(
                o => o.Status != "Completed" && o.Status != "Cancelled" && o.DriverId != null, 
                cancellationToken);

            var activeDriverIds = activeOrderDriverIds
                .Where(o => o.DriverId.HasValue)
                .Select(o => o.DriverId!.Value)
                .ToList();

            return await driverRepository.FindAsync(d => !activeDriverIds.Contains(d.Id), cancellationToken);
        }

        public async Task<Driver> UpdateDriverAsync(Driver driver, CancellationToken cancellationToken = default)
        {
            var driverRepository = _unitOfWork.Repository<Driver>();

            // Check if license number already exists (excluding current driver)
            if (await driverRepository.AnyAsync(d => d.LicenseNumber == driver.LicenseNumber && d.Id != driver.Id, cancellationToken))
            {
                throw new InvalidOperationException("A driver with this license number already exists");
            }

            driver.UpdatedAt = DateTime.UtcNow;
            await driverRepository.UpdateAsync(driver, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return driver;
        }

        public async Task DeleteDriverAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var driverRepository = _unitOfWork.Repository<Driver>();
            await driverRepository.RemoveByIdAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> IsLicenseNumberAvailableAsync(string licenseNumber, Guid? excludeId = null, CancellationToken cancellationToken = default)
        {
            var driverRepository = _unitOfWork.Repository<Driver>();
            
            var query = driverRepository.FindAsync(d => d.LicenseNumber == licenseNumber, cancellationToken);
            var drivers = await query;
            
            if (excludeId.HasValue)
            {
                drivers = drivers.Where(d => d.Id != excludeId.Value);
            }

            return !drivers.Any();
        }
    }
}
