using System;

namespace MyFirstApi.Services;

public interface IOrderService
{
    // Method to create an order
    void CreateOrder(Guid gameId, int quantity, Guid userId);

}
