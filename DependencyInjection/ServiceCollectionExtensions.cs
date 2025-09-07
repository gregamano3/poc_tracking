using Microsoft.EntityFrameworkCore;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Contracts.Services;
using poc_tracking.Data;
using poc_tracking.Models;
using poc_tracking.Repositories;
using poc_tracking.Services;

namespace poc_tracking.DependencyInjection
{
    /// <summary>
    /// Extension methods for configuring dependency injection
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds all application services to the dependency injection container
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Add Entity Framework
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            // Add Unit of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Add Repositories - Use tenant-aware repositories for tenant entities
            services.AddScoped<IRepository<Tenant>, BaseRepository<Tenant>>(); // Tenant is not tenant-aware
            services.AddScoped<IRepository<User>, TenantAwareRepository<User>>();
            services.AddScoped<IRepository<Driver>, TenantAwareRepository<Driver>>();
            services.AddScoped<IRepository<Order>, TenantAwareRepository<Order>>();
            services.AddScoped<IRepository<Location>, TenantAwareRepository<Location>>();
            services.AddScoped<IRepository<Client>, TenantAwareRepository<Client>>();
            services.AddScoped<IRepository<DriverLocation>, TenantAwareRepository<DriverLocation>>();
            services.AddScoped<IRepository<DriverCurrentLocation>, BaseRepository<DriverCurrentLocation>>();

            // Add Read-Only Repositories - Use tenant-aware repositories for tenant entities
            services.AddScoped<IReadOnlyRepository<Tenant>, ReadOnlyRepository<Tenant>>(); // Tenant is not tenant-aware
            services.AddScoped<IReadOnlyRepository<User>, TenantAwareRepository<User>>();
            services.AddScoped<IReadOnlyRepository<Driver>, TenantAwareRepository<Driver>>();
            services.AddScoped<IReadOnlyRepository<Order>, TenantAwareRepository<Order>>();
            services.AddScoped<IReadOnlyRepository<Location>, TenantAwareRepository<Location>>();
            services.AddScoped<IReadOnlyRepository<Client>, TenantAwareRepository<Client>>();
            services.AddScoped<IReadOnlyRepository<DriverLocation>, TenantAwareRepository<DriverLocation>>();
            services.AddScoped<IReadOnlyRepository<DriverCurrentLocation>, ReadOnlyRepository<DriverCurrentLocation>>();

            // Add Specification Repositories - Use tenant-aware repositories for tenant entities
            services.AddScoped<ISpecificationRepository<Tenant>, SpecificationRepository<Tenant>>(); // Tenant is not tenant-aware
            services.AddScoped<ISpecificationRepository<User>, TenantAwareRepository<User>>();
            services.AddScoped<ISpecificationRepository<Driver>, TenantAwareRepository<Driver>>();
            services.AddScoped<ISpecificationRepository<Order>, TenantAwareRepository<Order>>();
            services.AddScoped<ISpecificationRepository<Location>, TenantAwareRepository<Location>>();
            services.AddScoped<ISpecificationRepository<Client>, TenantAwareRepository<Client>>();
            services.AddScoped<ISpecificationRepository<DriverLocation>, TenantAwareRepository<DriverLocation>>();
            services.AddScoped<ISpecificationRepository<DriverCurrentLocation>, SpecificationRepository<DriverCurrentLocation>>();

            // Add Domain-Specific Repositories
            services.AddScoped<ITenantRepository, TenantRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IDriverRepository, DriverRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IDriverLocationRepository, DriverLocationRepository>();

            // Add Services
            services.AddScoped<ITenantService, TenantService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IDriverService, DriverService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<ILocationService, LocationService>();
            services.AddScoped<IDriverLocationService, DriverLocationService>();
            services.AddScoped<IClerkService, ClerkService>();
            services.AddScoped<ITenantContext, TenantContext>();

            // Add HTTP Context Accessor for Clerk service and tenant context
            services.AddHttpContextAccessor();

            return services;
        }
    }
}
