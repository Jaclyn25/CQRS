using CQRS.Commands;
using CQRS.Interfaces;
using CQRS.Models;
using MediatR;

namespace CQRS.Handlers.CommandsHandler
{
    public class CreateWalletCommandHandler : IRequestHandler<CreateWalletCommand, WalletModel>
    {
        private readonly IWalletServices _walletServices;

        public CreateWalletCommandHandler(IWalletServices walletServices)
        {
            _walletServices = walletServices;
        }

        public async Task<WalletModel> Handle(CreateWalletCommand request, CancellationToken cancellationToken)
        {
            var wallet = _walletServices.CreateWallet(request.UserId, request.Currency);
            return await Task.FromResult(wallet);
        }
    }
}
