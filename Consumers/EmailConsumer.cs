using System;
using MassTransit;
using MyFirstApi.Services;

namespace MyFirstApi.Consumers;

// create a consumer for email notification when order is created
public class EmailConsumer : IConsumer<OrderCreatedEvent>
{
    private readonly IEmailService _emailService;

    public EmailConsumer(IEmailService emailService)
    {
        _emailService = emailService;
    }


    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        var message = context.Message; 
        // process the order created event and send email notification
        Console.WriteLine($"Received OrderCreatedEvent for OrderId: {message.OrderId}, GameName: {message.GameName}, Quantity: {message.Quantity}, Price: {message.Price}, UserId: {message.UserId}, CreatedAt: {message.CreatedAt}");
        // here you can integrate with an email service to send the notification  
        string subject = $"Order Confirmation: {message.GameName}";
        
        string htmlBody = $@"
            <h1>Thank you for your purchase!</h1>
            <p><strong>Game:</strong> {message.GameName}</p>
            <p><strong>Quantity:</strong> {message.Quantity}</p>
            <p><strong>Total Price:</strong> ${message.Price * message.Quantity}</p>
            <p>Order ID: {message.OrderId}</p>";

        // 3. Use the service to talk to Amazon SES
        // Assuming 'message.UserEmail' exists, otherwise replace with a verified test email
        await _emailService.SendEmailAsync(
            to: "regmi.sobit@gmail.com", // In production: message.UserEmail
            subject: subject,
            body: htmlBody,
            cancellationToken: context.CancellationToken
        );  
        
        
    }
}