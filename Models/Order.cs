using System;

namespace MyFirstApi.Models;

public class Order
{
    public Guid Id { get; set; }

    public Guid GameId { get; set; } // reference to the game being ordered

    
    public required string GameName { get; set; } // for snapshot of game name at the time of order
    public int Quantity { get; set; }
    public decimal Price { get; set; } // for snapshot of price at the time of order

    public required string UserId { get; set; } // reference to the user who made the order
    public DateTime CreatedAt { get; set; }
}
