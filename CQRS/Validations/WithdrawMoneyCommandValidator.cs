using CQRS.Commands;
using FluentValidation;

namespace CQRS.Validations
{
    public class WithdrawMoneyCommandValidator : AbstractValidator<WithdrawMoneyCommand>
    {
        public WithdrawMoneyCommandValidator()
        {
            RuleFor(w => w.WalletId).GreaterThan(0).WithMessage("WalletId must be greater than zero.");
            RuleFor(w => w.Amount).GreaterThan(0).WithMessage("Withdrawal amount must be greater than zero.");
        }
    }
}
