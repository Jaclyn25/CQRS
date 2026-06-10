using FluentValidation;

namespace CQRS.Validations
{
    public class AddUSerCommandValidator : AbstractValidator<AddUSerCommand>
    {
        public AddUSerCommandValidator()
        {
            RuleFor(o => o.id).NotEqual(0);
            RuleFor(o => o.name).NotEmpty().WithMessage("Name is required.");
            RuleFor(o => o.email).NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
        }
    }
}
