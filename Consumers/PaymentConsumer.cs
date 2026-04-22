using System;
using MassTransit;

namespace MyFirstApi.Consumers;
// create a consumer for payment processing when order is created
public class PaymentConsumer : IConsumer<OrderCreatedEvent>
{
    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {        var message = context.Message; 
        // process the order created event and perform payment processing
        Console.WriteLine($"Received OrderCreatedEvent for OrderId: {message.OrderId}, GameName: {message.GameName}, Quantity: {message.Quantity}, Price: {message.Price}, UserId: {message.UserId}, CreatedAt: {message.CreatedAt}");
        // here you can integrate with a payment gateway to process the payment 
    }
}
