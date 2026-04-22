using System;
using System.Collections.Generic;

namespace MyFirstApi.Models;


public enum OrderStatus
{
    Pending,
    Completed,
    Cancelled
}
public class Order
{
    public Guid Id { get; private set; }
    public Guid GameId { get; private set; }
    public string GameName { get; private set; } // Store the game name at the time of order creation
    public int Quantity { get; private set; }
    public decimal Price { get; private set; }// snapshot of the price at the time of order creation
    public string UserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal TotalPrice => Price * Quantity;

    public Order(Guid gameId, string gameName, int quantity, decimal price, string userId)
    {
        // 1. Run the validation logic
        Validate(gameId, gameName, quantity, price, userId);

        // 2. If we haven't thrown an exception, the data is safe to assign
        Id = Guid.NewGuid();
        GameId = gameId;
        GameName = gameName;
        Quantity = quantity;
        Price = price;
        UserId = userId;
        CreatedAt = DateTime.UtcNow;
        Status = OrderStatus.Pending;
    }

    private void Validate(Guid gameId, string gameName, int quantity, decimal price, string userId)
    {
        var errors = new Dictionary<string, List<string>>();

        // Helper to add errors to the dictionary
        void AddError(string field, string message)
        {
            if (!errors.ContainsKey(field)) errors[field] = new List<string>();
            errors[field].Add(message);
        }

        if (gameId == Guid.Empty) 
            AddError(nameof(GameId), "Game ID cannot be an empty GUID.");

        if (string.IsNullOrWhiteSpace(gameName)) 
            AddError(nameof(GameName), "The game name snapshot cannot be empty.");

        if (quantity <= 0) 
            AddError(nameof(Quantity), "Quantity must be at least 1.");

        if (price < 0) 
            AddError(nameof(Price), "Price cannot be negative.");

        if (string.IsNullOrWhiteSpace(userId)) 
            AddError(nameof(UserId), "The User ID is required to place an order.");

        // If we found any issues, throw your custom ValidationException
        if (errors.Count > 0)
        {
            throw new ValidationException("Order creation failed due to invalid data.", errors);
        }
    }
}