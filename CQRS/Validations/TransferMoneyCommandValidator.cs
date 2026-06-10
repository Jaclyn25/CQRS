using CQRS.Commands;
using FluentValidation;

namespace CQRS.Validations
{
    public class TransferMoneyCommandValidator : AbstractValidator<TransferMoneyCommand>
    {
        public TransferMoneyCommandValidator()
        {
            RuleFor(t => t.FromWalletId).GreaterThan(0).WithMessage("FromWalletId must be greater than zero.");
            RuleFor(t => t.ToWalletId).GreaterThan(0).WithMessage("ToWalletId must be greater than zero.");
            RuleFor(t => t.FromWalletId).NotEqual(t => t.ToWalletId).WithMessage("Cannot transfer to the same wallet.");
            RuleFor(t => t.Amount).GreaterThan(0).WithMessage("Transfer amount must be greater than zero.");
        }
    }
}
