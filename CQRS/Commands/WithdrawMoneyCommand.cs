using CQRS.Models;
using MediatR;

namespace CQRS.Commands
{
    public class WithdrawMoneyCommand : IRequest<WalletModel>
    {
        public int WalletId { get; set; }
        public decimal Amount { get; set; }

        public WithdrawMoneyCommand(int walletId, decimal amount)
        {
            WalletId = walletId;
            Amount = amount;
        }
    }
}
