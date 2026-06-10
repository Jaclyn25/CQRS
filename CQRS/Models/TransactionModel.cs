namespace CQRS.Models
{
    public class TransactionModel
    {
        public int Id { get; set; }
        public int WalletId { get; set; }
        public string Type { get; set; } // Deposit, Withdraw, TransferIn, TransferOut
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
    }
}
