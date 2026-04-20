using System;

namespace MyFirstApi.Dtos;

public class OrderResponseDto
{
// create dto for order

    public Guid Id { get; set; }
    public  required string GameName { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt  { get; set; }
}


// create a dto for creating an order
public class CreateOrderDto
{
    public Guid GameId { get; set; }
    public int Quantity { get; set; }
}

//  