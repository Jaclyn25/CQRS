using CQRS.Models;
using MediatR;

namespace CQRS.Queries
{
    public class GetWalletBalanceQuery : IRequest<WalletModel>
    {
        public int WalletId { get; set; }

        public GetWalletBalanceQuery(int walletId)
        {
            WalletId = walletId;
        }
    }
}
