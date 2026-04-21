using System;
using MassTransit;

namespace MyFirstApi.Consumers;

// create a consumer for email notification when order is created
public class EmailConsumer : IConsumer<OrderCreatedEvent>
{
    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        var message = context.Message; 
        // process the order created event and send email notification
        Console.WriteLine($"Received OrderCreatedEvent for OrderId: {message.OrderId}, GameName: {message.GameName}, Quantity: {message.Quantity}, Price: {message.Price}, UserId: {message.UserId}, CreatedAt: {message.CreatedAt}");
        // here you can integrate with an email service to send the notification    
        
    }
}