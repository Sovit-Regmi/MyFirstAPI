using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Net.Http.Headers;

namespace MyFirstApi.Models;

public class Game
{
   
    public  Guid Id { get; private set; }
    public  string Name { get; private set; }
    public DateOnly ReleaseDate { get; private set; }

    public decimal CostPrice { get; private set;}

    public bool IsReleased {get; private set;}

    public  string OwnerId { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }


    public Game(string name,DateOnly releaseDate, decimal costPrice, string ownerId)
    {
        if (string.IsNullOrWhiteSpace(ownerId))
        {
            throw new ValidationException("OwnerId cannot be null or empty.", new Dictionary<string, List<string>>
            {
                { nameof(ownerId), new List<string> { "OwnerId is required." } }
            });
        }
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        OwnerId = ownerId;

        UpdateName(name);
        UpdateReleaseDate(releaseDate);
        UpdatePricing(costPrice);
    }

    // method that protects entities state
    public void UpdatePricing(decimal newPrice)
    {
        if (newPrice < 0)
        {
            var errors = new Dictionary<string, List<string>>
            {
                { nameof(newPrice), new List<string> { "Price cannot be negative." } }
            };
            throw new ValidationException("Invalid price value.", errors);
            
        }

        
        CostPrice = newPrice;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateReleaseDate(DateOnly newDate)
    {
        if (newDate > DateOnly.FromDateTime(DateTime.UtcNow))
        {
            var errors = new Dictionary<string, List<string>>
            {
                { nameof(newDate), new List<string> { "Release date cannot be in the future." } }
            };
            throw new ValidationException("Invalid release date.", errors);
        }
        ReleaseDate = newDate;
        UpdatedAt = DateTime.UtcNow;

            
    }

    public void UpdateName(string newName)
    {
        var errors = new Dictionary<string, List<string>>();
        if (string.IsNullOrWhiteSpace(newName))
        {
            errors.Add(nameof(newName), new List<string> { "Name cannot be empty." });
        
        }
        if (newName.Length > 100)
        {
            if (!errors.ContainsKey(nameof(newName)))
                errors.Add(nameof(newName), new List<string>());
            errors[nameof(newName)].Add("Name cannot exceed 100 characters.");
        }
        if (errors.Count > 0)
        throw new ValidationException("Invalid name value.", errors);

        Name = newName;
        UpdatedAt = DateTime.UtcNow;
    }
       
            
}
