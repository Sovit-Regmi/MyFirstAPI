using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Net.Http.Headers;

namespace MyFirstApi.Models;

public class Game
{
   
    public  Guid Id { get; set; }
    public required string Name { get; set; }
    public DateOnly ReleaseDate { get; set; }

    public decimal CostPrice { get; set;}

    public bool IsReleased {get; set;}

    public required string OwnerId { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }


}
