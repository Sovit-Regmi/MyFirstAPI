using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Amazon.SimpleEmailV2;
using Amazon.SimpleEmailV2.Model;

namespace MyFirstApi.Services;

public class SesEmailService : IEmailService
{
    private readonly IAmazonSimpleEmailServiceV2 _sesClient;

    public SesEmailService(IAmazonSimpleEmailServiceV2 sesClient)
    {
        _sesClient = sesClient;
    }

    public async Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken)
    {
        var sendRequest = new SendEmailRequest
        {
            FromEmailAddress = "regmi.sobit@gmail.com",
            Destination = new Destination
            {
                // Note: Changed hardcoded email to the 'to' parameter
                ToAddresses = new List<string> { to } 
            },
            Content = new EmailContent
            {
                Simple = new Message
                {
                    // V2 requires setting the Data property
                    Subject = new Content { Data = subject },
                    Body = new Body
                    {
                        Html = new Content { Data = body }
                    }
                }
            }
        };

        // You must 'await' this call so the Task completes properly
        await _sesClient.SendEmailAsync(sendRequest, cancellationToken);
    }
}