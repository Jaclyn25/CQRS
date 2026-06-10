using CQRS.Commands;
using FluentValidation;

namespace CQRS.Validations
{
    public class CreateWalletCommandValidator : AbstractValidator<CreateWalletCommand>
    {
        public CreateWalletCommandValidator()
        {
            RuleFor(w => w.UserId).GreaterThan(0).WithMessage("UserId must be greater than zero.");
            RuleFor(w => w.Currency).NotEmpty().WithMessage("Currency is required.");
        }
    }
}
