using CQRS.Commands;
using CQRS.Interfaces;
using CQRS.Models;
using CQRS.Events;
using CQRS.Events;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using System.Threading;
using System.Threading.Tasks;

namespace CQRS.Handlers.CommandsHandler
{
    public class DepositMoneyCommandHandler : IRequestHandler<DepositMoneyCommand, WalletModel>
    {
        private readonly IWalletServices _walletServices;
        private readonly IMediator _mediator;

        public DepositMoneyCommandHandler(IWalletServices walletServices, IMediator mediator)
        {
            _walletServices = walletServices;
            _mediator = mediator;
        }

        public async Task<WalletModel> Handle(DepositMoneyCommand request, CancellationToken cancellationToken)
        {
            var wallet = _walletServices.Deposit(request.WalletId, request.Amount);
            await _mediator.Publish(new TransactionCompletedEvent(wallet.Id, "Deposit", request.Amount), cancellationToken);
            return await Task.FromResult(wallet);
        }
    }
}
