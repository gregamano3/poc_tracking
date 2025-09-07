using poc_tracking.Contracts.Repositories;
using poc_tracking.Contracts.Services;
using poc_tracking.Models;

namespace poc_tracking.Services
{
    /// <summary>
    /// Service implementation for user operations
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<User> CreateUserAsync(string clerkUserId, string fullName, string email, Guid? tenantId = null, CancellationToken cancellationToken = default)
        {
            var userRepository = _unitOfWork.Repository<User>();

            // Check if Clerk user ID already exists
            var existingClerkUser = await userRepository.FirstOrDefaultAsync(u => u.ClerkUserId == clerkUserId, cancellationToken);
            if (existingClerkUser != null)
            {
                throw new InvalidOperationException("A user with this Clerk ID already exists");
            }

            // Check if email already exists
            var existingEmail = await userRepository.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
            if (existingEmail != null)
            {
                throw new InvalidOperationException("A user with this email already exists");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                ClerkUserId = clerkUserId,
                FullName = fullName,
                Email = email,
                TenantId = tenantId ?? Guid.Empty, // Use empty GUID if no tenant specified
                CreatedAt = DateTime.UtcNow
            };

            await userRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return user;
        }

        public async Task<User?> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var userRepository = _unitOfWork.Repository<User>();
            return await userRepository.GetByIdAsync(id, cancellationToken);
        }

        public async Task<User?> GetUserByClerkIdAsync(string clerkUserId, CancellationToken cancellationToken = default)
        {
            var userRepository = _unitOfWork.Repository<User>();
            return await userRepository.FirstOrDefaultAsync(u => u.ClerkUserId == clerkUserId, cancellationToken);
        }

        public async Task<User?> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            var userRepository = _unitOfWork.Repository<User>();
            return await userRepository.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync(CancellationToken cancellationToken = default)
        {
            var userRepository = _unitOfWork.Repository<User>();
            return await userRepository.GetAllAsync(cancellationToken);
        }

        public async Task<IEnumerable<User>> GetUsersByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
        {
            var userRepository = _unitOfWork.Repository<User>();
            return await userRepository.FindAsync(u => u.TenantId == tenantId, cancellationToken);
        }

        public async Task<User> UpdateUserAsync(User user, CancellationToken cancellationToken = default)
        {
            var userRepository = _unitOfWork.Repository<User>();

            // Check if email already exists (excluding current user)
            var existingEmail = await userRepository.FirstOrDefaultAsync(u => u.Email == user.Email && u.Id != user.Id, cancellationToken);
            if (existingEmail != null)
            {
                throw new InvalidOperationException("A user with this email already exists");
            }

            user.UpdatedAt = DateTime.UtcNow;
            await userRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return user;
        }

        public async Task AssignUserToTenantAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken = default)
        {
            var userRepository = _unitOfWork.Repository<User>();
            var user = await userRepository.GetByIdAsync(userId, cancellationToken);
            
            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }

            user.TenantId = tenantId;
            user.UpdatedAt = DateTime.UtcNow;

            await userRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task RemoveUserFromTenantAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var userRepository = _unitOfWork.Repository<User>();
            var user = await userRepository.GetByIdAsync(userId, cancellationToken);
            
            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }

            user.TenantId = Guid.Empty; // Set to empty GUID to remove from tenant
            user.UpdatedAt = DateTime.UtcNow;

            await userRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteUserAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var userRepository = _unitOfWork.Repository<User>();
            await userRepository.RemoveByIdAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> IsEmailAvailableAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default)
        {
            var userRepository = _unitOfWork.Repository<User>();
            
            var query = userRepository.FindAsync(u => u.Email == email, cancellationToken);
            var users = await query;
            
            if (excludeId.HasValue)
            {
                users = users.Where(u => u.Id != excludeId.Value);
            }

            return !users.Any();
        }
    }
}
