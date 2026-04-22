using System;

namespace MyFirstApi;


// create an event class for order created event for sns topic

public class OrderCreatedEvent
{
    public Guid OrderId { get; init; }
    public Guid GameId { get; init; }
    public required string GameName { get; init; }
    public int Quantity { get; init; }
    public decimal Price { get; init; }
    public required string UserId { get; init; }
    public DateTime CreatedAt { get; init; }
    
    public  int Version { get; init; } = 1;

    public required string CorrelationId { get; init; }
}
