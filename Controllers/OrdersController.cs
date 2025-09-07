using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using poc_tracking.Models.DTOs;
using poc_tracking.Models.Responses;
using poc_tracking.Models;
using poc_tracking.Contracts.Services;

namespace poc_tracking.Controllers
{
    /// <summary>
    /// Controller for managing orders
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : BaseController
    {
        private readonly IOrderService _orderService;
        private readonly ITenantContext _tenantContext;

        public OrdersController(IOrderService orderService, ITenantContext tenantContext)
        {
            _orderService = orderService;
            _tenantContext = tenantContext;
        }

        /// <summary>
        /// Gets all orders for the current tenant
        /// </summary>
        /// <returns>List of all orders for the current tenant</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<OrderDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetOrders()
        {
            try
            {
                // Tenant context ensures we only get orders for the current tenant
                var tenantId = _tenantContext.RequireTenantId();
                var userRole = _tenantContext.GetCurrentUserRole();
                
                var orders = await _orderService.GetAllOrdersAsync();
                var orderDtos = orders.Select(o => new OrderDto
                {
                    Id = o.Id,
                    ClientId = o.ClientId,
                    PickupLocationId = o.PickupLocationId,
                    DropoffLocationId = o.DropoffLocationId,
                    DriverId = o.DriverId,
                    Status = o.Status,
                    RequestedAt = o.RequestedAt,
                    CreatedAt = o.CreatedAt,
                    UpdatedAt = o.UpdatedAt,
                    CreatedBy = o.CreatedBy,
                    UpdatedBy = o.UpdatedBy
                }).ToList();

                return CreateResponse(200, $"Orders retrieved successfully for tenant {tenantId} (User role: {userRole})", orderDtos);
            }
            catch (UnauthorizedAccessException ex)
            {
                return CreateResponse(401, ex.Message);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"An error occurred while retrieving orders: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets a specific order by ID
        /// </summary>
        /// <param name="id">The order ID</param>
        /// <returns>The order if found</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<OrderDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetOrder(Guid id)
        {
            try
            {
                var order = await _orderService.GetOrderByIdAsync(id);
                if (order == null)
                {
                    return CreateResponse(404, "Order not found");
                }

                var orderDto = new OrderDto
                {
                    Id = order.Id,
                    ClientId = order.ClientId,
                    PickupLocationId = order.PickupLocationId,
                    DropoffLocationId = order.DropoffLocationId,
                    DriverId = order.DriverId,
                    Status = order.Status,
                    RequestedAt = order.RequestedAt,
                    CreatedAt = order.CreatedAt,
                    UpdatedAt = order.UpdatedAt,
                    CreatedBy = order.CreatedBy,
                    UpdatedBy = order.UpdatedBy
                };

                return CreateResponse(200, "Order retrieved successfully", orderDto);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"An error occurred while retrieving the order: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets orders by client ID
        /// </summary>
        /// <param name="clientId">The client ID</param>
        /// <returns>List of orders for the client</returns>
        [HttpGet("client/{clientId}")]
        [ProducesResponseType(typeof(ApiResponse<List<OrderDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetOrdersByClient(Guid clientId)
        {
            try
            {
                var orders = await _orderService.GetOrdersByClientAsync(clientId);
                var orderDtos = orders.Select(o => new OrderDto
                {
                    Id = o.Id,
                    ClientId = o.ClientId,
                    PickupLocationId = o.PickupLocationId,
                    DropoffLocationId = o.DropoffLocationId,
                    DriverId = o.DriverId,
                    Status = o.Status,
                    RequestedAt = o.RequestedAt,
                    CreatedAt = o.CreatedAt,
                    UpdatedAt = o.UpdatedAt,
                    CreatedBy = o.CreatedBy,
                    UpdatedBy = o.UpdatedBy
                }).ToList();

                return CreateResponse(200, "Client orders retrieved successfully", orderDtos);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"An error occurred while retrieving client orders: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets orders by driver ID
        /// </summary>
        /// <param name="driverId">The driver ID</param>
        /// <returns>List of orders for the driver</returns>
        [HttpGet("driver/{driverId}")]
        [ProducesResponseType(typeof(ApiResponse<List<OrderDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetOrdersByDriver(Guid driverId)
        {
            try
            {
                var orders = await _orderService.GetOrdersByDriverAsync(driverId);
                var orderDtos = orders.Select(o => new OrderDto
                {
                    Id = o.Id,
                    ClientId = o.ClientId,
                    PickupLocationId = o.PickupLocationId,
                    DropoffLocationId = o.DropoffLocationId,
                    DriverId = o.DriverId,
                    Status = o.Status,
                    RequestedAt = o.RequestedAt,
                    CreatedAt = o.CreatedAt,
                    UpdatedAt = o.UpdatedAt,
                    CreatedBy = o.CreatedBy,
                    UpdatedBy = o.UpdatedBy
                }).ToList();

                return CreateResponse(200, "Driver orders retrieved successfully", orderDtos);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"An error occurred while retrieving driver orders: {ex.Message}");
            }
        }

        /// <summary>
        /// Creates a new order
        /// </summary>
        /// <param name="createOrderDto">The order creation data</param>
        /// <returns>The created order</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<OrderDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto createOrderDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return CreateResponse(400, "Invalid order data");
                }

                var order = await _orderService.CreateOrderAsync(
                    createOrderDto.ClientId,
                    createOrderDto.PickupLocationId,
                    createOrderDto.DropoffLocationId,
                    createOrderDto.RequestedAt);

                var orderDto = new OrderDto
                {
                    Id = order.Id,
                    ClientId = order.ClientId,
                    PickupLocationId = order.PickupLocationId,
                    DropoffLocationId = order.DropoffLocationId,
                    DriverId = order.DriverId,
                    Status = order.Status,
                    RequestedAt = order.RequestedAt,
                    CreatedAt = order.CreatedAt,
                    UpdatedAt = order.UpdatedAt,
                    CreatedBy = order.CreatedBy,
                    UpdatedBy = order.UpdatedBy
                };

                return CreateResponse(201, "Order created successfully", orderDto);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"An error occurred while creating the order: {ex.Message}");
            }
        }

        /// <summary>
        /// Assigns a driver to an order
        /// </summary>
        /// <param name="id">The order ID</param>
        /// <param name="assignDriverDto">The driver assignment data</param>
        /// <returns>The updated order</returns>
        [HttpPut("{id}/assign-driver")]
        [ProducesResponseType(typeof(ApiResponse<OrderDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> AssignDriver(Guid id, [FromBody] AssignDriverDto assignDriverDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return CreateResponse(400, "Invalid assignment data");
                }

                var order = await _orderService.AssignDriverAsync(id, assignDriverDto.DriverId);
                if (order == null)
                {
                    return CreateResponse(404, "Order not found");
                }

                var orderDto = new OrderDto
                {
                    Id = order.Id,
                    ClientId = order.ClientId,
                    PickupLocationId = order.PickupLocationId,
                    DropoffLocationId = order.DropoffLocationId,
                    DriverId = order.DriverId,
                    Status = order.Status,
                    RequestedAt = order.RequestedAt,
                    CreatedAt = order.CreatedAt,
                    UpdatedAt = order.UpdatedAt,
                    CreatedBy = order.CreatedBy,
                    UpdatedBy = order.UpdatedBy
                };

                return CreateResponse(200, "Driver assigned successfully", orderDto);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"An error occurred while assigning the driver: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates order status
        /// </summary>
        /// <param name="id">The order ID</param>
        /// <param name="updateStatusDto">The status update data</param>
        /// <returns>The updated order</returns>
        [HttpPut("{id}/status")]
        [ProducesResponseType(typeof(ApiResponse<OrderDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusDto updateStatusDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return CreateResponse(400, "Invalid status data");
                }

                var order = await _orderService.UpdateOrderStatusAsync(id, updateStatusDto.Status);
                if (order == null)
                {
                    return CreateResponse(404, "Order not found");
                }

                var orderDto = new OrderDto
                {
                    Id = order.Id,
                    ClientId = order.ClientId,
                    PickupLocationId = order.PickupLocationId,
                    DropoffLocationId = order.DropoffLocationId,
                    DriverId = order.DriverId,
                    Status = order.Status,
                    RequestedAt = order.RequestedAt,
                    CreatedAt = order.CreatedAt,
                    UpdatedAt = order.UpdatedAt,
                    CreatedBy = order.CreatedBy,
                    UpdatedBy = order.UpdatedBy
                };

                return CreateResponse(200, "Order status updated successfully", orderDto);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"An error occurred while updating the order status: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes an order
        /// </summary>
        /// <param name="id">The order ID</param>
        /// <returns>Success message</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> DeleteOrder(Guid id)
        {
            try
            {
                var success = await _orderService.DeleteOrderAsync(id);
                if (!success)
                {
                    return CreateResponse(404, "Order not found");
                }

                return CreateResponse(200, "Order deleted successfully");
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"An error occurred while deleting the order: {ex.Message}");
            }
        }
    }
}
