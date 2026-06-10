using CQRS.Interfaces;
using CQRS.Models;
using CQRS.Queries;
using MediatR;

namespace CQRS.Handlers.QueriesHandler
{
    public class GetWalletBalanceQueryHandler : IRequestHandler<GetWalletBalanceQuery, WalletModel>
    {
        private readonly IWalletServices _walletServices;

        public GetWalletBalanceQueryHandler(IWalletServices walletServices)
        {
            _walletServices = walletServices;
        }

        public async Task<WalletModel> Handle(GetWalletBalanceQuery request, CancellationToken cancellationToken)
        {
            var wallet = _walletServices.GetWallet(request.WalletId);
            return await Task.FromResult(wallet);
        }
    }
}
