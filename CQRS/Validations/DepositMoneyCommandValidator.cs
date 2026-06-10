using CQRS.Commands;
using FluentValidation;

namespace CQRS.Validations
{
    public class DepositMoneyCommandValidator : AbstractValidator<DepositMoneyCommand>
    {
        public DepositMoneyCommandValidator()
        {
            RuleFor(w => w.WalletId).GreaterThan(0).WithMessage("WalletId must be greater than zero.");
            RuleFor(w => w.Amount).GreaterThan(0).WithMessage("Deposit amount must be greater than zero.");
        }
    }
}
