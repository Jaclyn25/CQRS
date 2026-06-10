using MediatR;

namespace CQRS.Events
{
    public class TransactionCompletedEvent : INotification
    {
        public int WalletId { get; set; }
        public string TransactionType { get; set; }
        public decimal Amount { get; set; }
        public DateTime Timestamp { get; set; }

        public TransactionCompletedEvent(int walletId, string transactionType, decimal amount)
        {
            WalletId = walletId;
            TransactionType = transactionType;
            Amount = amount;
            Timestamp = DateTime.UtcNow;
        }
    }
}
