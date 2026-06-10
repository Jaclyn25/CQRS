using MediatR;

namespace CQRS.Commands
{
    public class TransferMoneyCommand : IRequest<bool>
    {
        public int FromWalletId { get; set; }
        public int ToWalletId { get; set; }
        public decimal Amount { get; set; }

        public TransferMoneyCommand(int fromWalletId, int toWalletId, decimal amount)
        {
            FromWalletId = fromWalletId;
            ToWalletId = toWalletId;
            Amount = amount;
        }
    }
}
