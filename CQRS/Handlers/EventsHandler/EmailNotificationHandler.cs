using CQRS.Events;
using MediatR;

namespace CQRS.Handlers.EventsHandler
{
    public class EmailNotificationHandler : INotificationHandler<TransactionCompletedEvent>
    {
        public Task Handle(TransactionCompletedEvent notification, CancellationToken cancellationToken)
        {
            // Simulate sending an email
            Console.WriteLine($"[EMAIL SENT] Wallet {notification.WalletId} had a {notification.TransactionType} of {notification.Amount:C} at {notification.Timestamp}.");
            return Task.CompletedTask;
        }
    }
}
