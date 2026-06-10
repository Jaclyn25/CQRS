using CQRS.Models;
using MediatR;

namespace CQRS.Commands
{
    public class DepositMoneyCommand : IRequest<WalletModel>
    {
        public int WalletId { get; set; }
        public decimal Amount { get; set; }

        public DepositMoneyCommand(int walletId, decimal amount)
        {
            WalletId = walletId;
            Amount = amount;
        }
    }
}
