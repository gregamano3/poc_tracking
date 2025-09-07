# Contracts and Interfaces

This directory contains all the contracts and interfaces for the trucking tracking application, implementing generic patterns and repository patterns.

## Structure

### Entities (`Contracts/Entities/`)
- **Base Interfaces:**
  - `IEntity` - Base interface for all entities with Id property
  - `IAuditableEntity` - Interface for entities with audit fields (CreatedAt, UpdatedAt, CreatedBy, UpdatedBy)
  - `ITenantEntity` - Interface for multi-tenant entities
  - `ISoftDeletableEntity` - Interface for soft deletable entities

- **Base Classes:**
  - `BaseEntity` - Abstract base class implementing IEntity
  - `BaseAuditableEntity` - Abstract base class with audit fields
  - `BaseTenantEntity` - Abstract base class for tenant-specific entities
  - `BaseSoftDeletableEntity` - Abstract base class for soft deletable entities

### Repositories (`Contracts/Repositories/`)
- **Generic Repository Interfaces:**
  - `IRepository<T>` - Generic CRUD operations
  - `IReadOnlyRepository<T>` - Read-only operations with pagination
  - `ISpecificationRepository<T>` - Specification pattern support
  - `ISpecification<T>` - Specification pattern interface
  - `IPagedResult<T>` - Pagination result interface

- **Unit of Work:**
  - `IUnitOfWork` - Transaction management and repository access
  - `ITransaction` - Database transaction interface

- **Domain-Specific Repositories:**
  - `ITenantRepository` - Tenant-specific operations
  - `IUserRepository` - User management operations
  - `IDriverRepository` - Driver management operations
  - `IOrderRepository` - Order management operations
  - `IDriverLocationRepository` - Driver location tracking operations

### Services (`Contracts/Services/`)
- **Base Service:**
  - `IService` - Base interface for all services

- **Domain Services:**
  - `ITenantService` - Tenant management business logic
  - `IUserService` - User management business logic
  - `IDriverService` - Driver management business logic
  - `IOrderService` - Order management business logic
  - `ILocationService` - Location management business logic
  - `IDriverLocationService` - Driver location tracking business logic

### Common (`Contracts/Common/`)
- **Result Pattern:**
  - `IResult<T>` - Generic result interface for operation outcomes
  - `IResult` - Non-generic result interface

- **Infrastructure:**
  - `ICacheService` - Caching operations
  - `ILogger` - Logging operations

## Key Features

### Generic Patterns
- **Repository Pattern:** Generic CRUD operations with type safety
- **Specification Pattern:** Complex query composition
- **Unit of Work Pattern:** Transaction management
- **Result Pattern:** Consistent error handling

### Multi-Tenant Support
- Tenant isolation through query filters
- Tenant-specific entity interfaces
- Automatic tenant context management

### Audit Trail
- Automatic creation and modification tracking
- User attribution for changes
- Timestamp management

### Performance Optimizations
- Pagination support
- Read-only repository variants
- Caching interfaces
- Indexed queries for geospatial data

## Usage Example

```csharp
// Repository usage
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
        
        var order = new Order
        {
            ClientId = clientId,
            PickupLocationId = pickupLocationId,
            DropoffLocationId = dropoffLocationId,
            RequestedAt = requestedAt,
            Status = "Pending"
        };
        
        var createdOrder = await orderRepository.AddAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return createdOrder;
    }
}
```

## Database Schema

The contracts work with the following main entities:
- **Tenants** - Multi-tenant organization support
- **Users** - User management with Clerk integration
- **Clients** - Client entities linked to users
- **Drivers** - Driver entities with license management
- **Orders** - Order management with pickup/dropoff locations
- **Locations** - Geographic locations with coordinates
- **DriverLocations** - Historical driver location tracking
- **DriverCurrentLocations** - Current driver positions

All entities now include audit fields (CreatedAt, UpdatedAt, CreatedBy, UpdatedBy) for comprehensive tracking.
