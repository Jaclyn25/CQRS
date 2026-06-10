using CQRS.Commands;
using CQRS.Interfaces;
using CQRS.Models;
using MediatR;
using CQRS.Events;

namespace CQRS.Handlers.CommandsHandler
{
    public class WithdrawMoneyCommandHandler : IRequestHandler<WithdrawMoneyCommand, WalletModel>
    {
        private readonly IWalletServices _walletServices;
        private readonly IMediator _mediator;

        public WithdrawMoneyCommandHandler(IWalletServices walletServices, IMediator mediator)
        {
            _walletServices = walletServices;
            _mediator = mediator;
        }

        public async Task<WalletModel> Handle(WithdrawMoneyCommand request, CancellationToken cancellationToken)
        {
            var wallet = _walletServices.Withdraw(request.WalletId, request.Amount);
            await _mediator.Publish(new TransactionCompletedEvent(wallet.Id, "Withdraw", request.Amount), cancellationToken);
            return await Task.FromResult(wallet);
        }
    }
}
