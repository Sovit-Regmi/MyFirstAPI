using System;

namespace MyFirstApi;


// create an event class for order created event for sns topic

public class OrderCreatedEvent
{
    public Guid OrderId { get; set; }
    public Guid GameId { get; set; }
    public required string GameName { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public Guid UserId { get; set; }
    public DateTime CreatedAt { get; set; }
}
