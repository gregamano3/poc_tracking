using Microsoft.EntityFrameworkCore;
using poc_tracking.Models;

namespace poc_tracking.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets for all entities
        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<DriverLocation> DriverLocations { get; set; }
        public DbSet<DriverCurrentLocation> DriverCurrentLocations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Tenant
            modelBuilder.Entity<Tenant>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // Configure User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ClerkUserId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Role).HasMaxLength(50).HasDefaultValue("member");
                
                // Unique constraint on ClerkUserId
                entity.HasIndex(e => e.ClerkUserId).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();

                // Foreign key relationship with Tenant
                entity.HasOne(e => e.Tenant)
                      .WithMany(t => t.Users)
                      .HasForeignKey(e => e.TenantId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure Client
            modelBuilder.Entity<Client>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                // Foreign key relationship with User
                entity.HasOne(e => e.User)
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Foreign key relationship with Tenant
                entity.HasOne<Tenant>()
                      .WithMany()
                      .HasForeignKey(e => e.TenantId)
                      .OnDelete(DeleteBehavior.Cascade);

                // One-to-many relationship with Orders
                entity.HasMany(e => e.Orders)
                      .WithOne(o => o.Client)
                      .HasForeignKey(o => o.ClientId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Driver
            modelBuilder.Entity<Driver>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.LicenseNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
                
                // Unique constraint on LicenseNumber
                entity.HasIndex(e => e.LicenseNumber).IsUnique();

                // Foreign key relationship with User
                entity.HasOne(e => e.User)
                      .WithMany(u => u.Drivers)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Foreign key relationship with Tenant
                entity.HasOne<Tenant>()
                      .WithMany()
                      .HasForeignKey(e => e.TenantId)
                      .OnDelete(DeleteBehavior.Cascade);

                // One-to-many relationship with Orders
                entity.HasMany(e => e.Orders)
                      .WithOne(o => o.Driver)
                      .HasForeignKey(o => o.DriverId)
                      .OnDelete(DeleteBehavior.SetNull);

                // One-to-many relationship with DriverLocations
                entity.HasMany(e => e.Locations)
                      .WithOne(dl => dl.Driver)
                      .HasForeignKey(dl => dl.DriverId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Order
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
                entity.Property(e => e.RequestedAt).IsRequired();

                // Foreign key relationships
                entity.HasOne(e => e.Client)
                      .WithMany(c => c.Orders)
                      .HasForeignKey(e => e.ClientId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.PickupLocation)
                      .WithMany()
                      .HasForeignKey(e => e.PickupLocationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.DropoffLocation)
                      .WithMany()
                      .HasForeignKey(e => e.DropoffLocationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Driver)
                      .WithMany(d => d.Orders)
                      .HasForeignKey(e => e.DriverId)
                      .OnDelete(DeleteBehavior.SetNull);

                // Foreign key relationship with Tenant
                entity.HasOne<Tenant>()
                      .WithMany()
                      .HasForeignKey(e => e.TenantId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Indexes for performance
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.RequestedAt);
            });

            // Configure Location
            modelBuilder.Entity<Location>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Address).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Latitude).IsRequired();
                entity.Property(e => e.Longitude).IsRequired();

                // Foreign key relationship with Tenant
                entity.HasOne<Tenant>()
                      .WithMany()
                      .HasForeignKey(e => e.TenantId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Index for geospatial queries
                entity.HasIndex(e => new { e.Latitude, e.Longitude });
            });

            // Configure DriverLocation (Historical)
            modelBuilder.Entity<DriverLocation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Latitude).IsRequired();
                entity.Property(e => e.Longitude).IsRequired();
                entity.Property(e => e.Timestamp).IsRequired();

                // Foreign key relationship with Driver
                entity.HasOne(e => e.Driver)
                      .WithMany(d => d.Locations)
                      .HasForeignKey(e => e.DriverId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Foreign key relationship with Tenant
                entity.HasOne<Tenant>()
                      .WithMany()
                      .HasForeignKey(e => e.TenantId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Indexes for performance
                entity.HasIndex(e => e.DriverId);
                entity.HasIndex(e => e.Timestamp);
                entity.HasIndex(e => new { e.DriverId, e.Timestamp });
            });

            // Configure DriverCurrentLocation
            modelBuilder.Entity<DriverCurrentLocation>(entity =>
            {
                entity.HasKey(e => e.DriverId);
                entity.Property(e => e.Latitude).IsRequired();
                entity.Property(e => e.Longitude).IsRequired();
                entity.Property(e => e.LastUpdated).IsRequired();

                // Foreign key relationship with Driver (1:1)
                entity.HasOne(e => e.Driver)
                      .WithOne()
                      .HasForeignKey<DriverCurrentLocation>(e => e.DriverId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Index for performance
                entity.HasIndex(e => e.LastUpdated);
            });

            // Multi-tenant data isolation
            // Add global query filters for tenant isolation
            modelBuilder.Entity<User>().HasQueryFilter(u => u.TenantId != null);
            modelBuilder.Entity<Client>().HasQueryFilter(c => c.User.TenantId != null);
            modelBuilder.Entity<Driver>().HasQueryFilter(d => d.User.TenantId != null);
            modelBuilder.Entity<Order>().HasQueryFilter(o => o.Client.User.TenantId != null);
        }
    }
}
