using CQRS.Interfaces;
using CQRS.Models;
using CQRS.Queries;
using MediatR;

namespace CQRS.Handlers.QueriesHandler
{
    public class GetWalletTransactionsQueryHandler : IRequestHandler<GetWalletTransactionsQuery, List<TransactionModel>>
    {
        private readonly IWalletServices _walletServices;

        public GetWalletTransactionsQueryHandler(IWalletServices walletServices)
        {
            _walletServices = walletServices;
        }

        public async Task<List<TransactionModel>> Handle(GetWalletTransactionsQuery request, CancellationToken cancellationToken)
        {
            var transactions = _walletServices.GetTransactions(request.WalletId);
            return await Task.FromResult(transactions);
        }
    }
}
