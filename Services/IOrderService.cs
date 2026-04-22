using System;
using MyFirstApi.Dtos;
using MyFirstApi.Models;

namespace MyFirstApi.Services;

public interface IOrderService
{
    // Method to create an order
    Task<Order> CreateOrderAsync(Guid gameId, string userId, CreateOrderDto dto, CancellationToken cancellationToken);

    Task<OrderResponseDto> GetOrderByIdAsync(Guid orderId, string userId, CancellationToken cancellationToken);

}
