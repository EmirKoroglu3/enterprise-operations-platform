using EOP.BuildingBlocks.Microsoft;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Graph.Me.SendMail;

namespace EOP.Infrastructure.Microsoft.Providers;

internal sealed class ExchangeProvider : IExchangeProvider
{
    public async Task<ExchangeMailResult> SendMailAsync(
        ExchangeMailRequest request, string accessToken, CancellationToken cancellationToken = default)
    {
        try
        {
            var client = MicrosoftGraphProvider.CreateGraphClient(accessToken);
            var message = new Message
            {
                Subject = request.Subject,
                Body = new ItemBody { Content = request.BodyHtml, ContentType = BodyType.Html },
                ToRecipients =
                [
                    new Recipient { EmailAddress = new EmailAddress { Address = request.ToAddress } }
                ]
            };

            if (!string.IsNullOrWhiteSpace(request.CcAddresses))
            {
                message.CcRecipients = request.CcAddresses.Split(';', ',')
                    .Select(a => a.Trim())
                    .Where(a => a.Length > 0)
                    .Select(a => new Recipient { EmailAddress = new EmailAddress { Address = a } })
                    .ToList();
            }

            if (request.Attachments is { Count: > 0 })
            {
                message.Attachments = request.Attachments.Select(a => new FileAttachment
                {
                    Name = a.FileName,
                    ContentType = a.ContentType,
                    ContentBytes = a.Content,
                    OdataType = "#microsoft.graph.fileAttachment"
                }).Cast<Attachment>().ToList();
            }

            await client.Me.SendMail.PostAsync(
                new SendMailPostRequestBody { Message = message, SaveToSentItems = true },
                cancellationToken: cancellationToken);
            return new ExchangeMailResult(null, true);
        }
        catch (Exception ex)
        {
            return new ExchangeMailResult(null, false, ex.Message);
        }
    }
}
