using CQRS.Models;
using MediatR;

namespace CQRS.Queries
{
    public class GetWalletTransactionsQuery : IRequest<List<TransactionModel>>
    {
        public int WalletId { get; set; }

        public GetWalletTransactionsQuery(int walletId)
        {
            WalletId = walletId;
        }
    }
}
