using Microsoft.EntityFrameworkCore;
using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Data;
using poc_tracking.Models;

namespace poc_tracking.Repositories
{
    /// <summary>
    /// Repository implementation for Driver entities
    /// </summary>
    public class DriverRepository : BaseRepository<Driver>, IDriverRepository
    {
        public DriverRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Driver?> GetByLicenseNumberAsync(string licenseNumber, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(d => d.LicenseNumber == licenseNumber, cancellationToken);
        }

        public async Task<IEnumerable<Driver>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.Where(d => d.UserId == userId).ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Driver>> GetAvailableDriversAsync(CancellationToken cancellationToken = default)
        {
            var activeOrderDriverIds = await _context.Orders
                .Where(o => o.Status != "Completed" && o.Status != "Cancelled" && o.DriverId != null)
                .Select(o => o.DriverId)
                .ToListAsync(cancellationToken);

            return await _dbSet
                .Where(d => !activeOrderDriverIds.Contains(d.Id))
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> IsLicenseNumberAvailableAsync(string licenseNumber, Guid? excludeId = null, CancellationToken cancellationToken = default)
        {
            var query = _dbSet.Where(d => d.LicenseNumber == licenseNumber);
            
            if (excludeId.HasValue)
            {
                query = query.Where(d => d.Id != excludeId.Value);
            }

            return !await query.AnyAsync(cancellationToken);
        }
    }
}
