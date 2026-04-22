using System;
using System.Diagnostics;
using MassTransit;
using MyFirstApi.Data;
using MyFirstApi.Dtos;
using MyFirstApi.Models;

namespace MyFirstApi.Services;

public class OrderService : IOrderService


{

    private readonly AppDbContext _dbContext;

    private readonly IPublishEndpoint _publishEndpoint;

    private static OrderResponseDto MapToDto(Order order)
    {
        return new OrderResponseDto
        {
            Id = order.Id,
            GameName = order.GameName,
            Quantity = order.Quantity,
            Price = order.Price,
            CreatedAt = order.CreatedAt
        };
    }
    public OrderService(AppDbContext dbContext, IPublishEndpoint publishEndpoint)
    {
        _dbContext = dbContext;
        _publishEndpoint = publishEndpoint;
    }

       
    public async Task<Order> CreateOrderAsync(Guid gameId, string userId, CreateOrderDto dto, CancellationToken cancellationToken)
    {
        


        var game = await _dbContext.Games.FindAsync(new object[] { gameId }, cancellationToken) ?? throw new NotFoundException($"Game with Id {gameId} not found.", "Game", gameId.ToString()); 

        var order = new Order(game.Id, game.Name, dto.Quantity, game.CostPrice, userId);
        var traceId = Activity.Current?.TraceId.ToString()
              ?? Guid.NewGuid().ToString();

        await _dbContext.Orders.AddAsync(order, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await _publishEndpoint.Publish(new OrderCreatedEvent
        {
            OrderId = order.Id,
            GameName = order.GameName,
            Quantity = order.Quantity,
            Price = order.Price,
            UserId = order.UserId,
            CreatedAt = order.CreatedAt,
            Version = 1,
            CorrelationId = traceId
        }, cancellationToken);

        return order;
    }
    
    public async Task<OrderResponseDto> GetOrderByIdAsync(Guid orderId, string userId, CancellationToken cancellationToken)
    {
        var order = await _dbContext.Orders.FindAsync(new object[] { orderId }, cancellationToken) ?? throw new NotFoundException($"Order with Id {orderId} not found.", "Order", orderId.ToString());

        if (order.UserId != userId)
        {
            throw new ForbiddenException("You do not have permission to access this order.", "Order Read");
        }
        return MapToDto(order);
        

    }
        
}
