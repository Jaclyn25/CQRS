using CQRS.Events;
using MediatR;

namespace CQRS.Handlers.EventsHandler
{
    public class SmsNotificationHandler : INotificationHandler<TransactionCompletedEvent>
    {
        public Task Handle(TransactionCompletedEvent notification, CancellationToken cancellationToken)
        {
            // Simulate sending an SMS
            Console.WriteLine($"[SMS SENT] Your wallet {notification.WalletId} performed a {notification.TransactionType} of {notification.Amount:C}.");
            return Task.CompletedTask;
        }
    }
}
