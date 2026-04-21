using System;
using MyFirstApi.Models;

namespace MyFirstApi.Services;

public class OrderService : IOrderService

{
    public void CreateOrder(Guid gameId, int quantity, Guid userId)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            GameId = gameId,
            Quantity = quantity,
            UserId = userId.ToString(),
            CreatedAt = DateTime.UtcNow,
            Price = 0, // In a real implementation, you would look up the game price and calculate this
            GameName = "" // In a real implementation, you would look up the game name and set this
        };
        OrderStore.Orders.Add(order);
    }
}
