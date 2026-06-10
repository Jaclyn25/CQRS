using CQRS.Events;

namespace CQRS.Handlers.CommandsHandler
{
    public class TransferMoneyCommandHandler : IRequestHandler<TransferMoneyCommand, bool>
    {
        private readonly IWalletServices _walletServices;
private readonly IMediator _mediator;

        public TransferMoneyCommandHandler(IWalletServices walletServices, IMediator mediator)
        {
            _walletServices = walletServices;
_mediator = mediator;
        }

        public async Task<bool> Handle(TransferMoneyCommand request, CancellationToken cancellationToken)
        {
            var result = _walletServices.Transfer(request.FromWalletId, request.ToWalletId, request.Amount);
            if (result) await _mediator.Publish(new TransactionCompletedEvent(request.FromWalletId, "Transfer", request.Amount), cancellationToken);
            return await Task.FromResult(result);
        }
    }
}
