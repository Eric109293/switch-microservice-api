using FluentValidation;

namespace App.Application.Customers.Commands.CreateCustomer;

public class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(x => x.Term)
            .NotEmpty().WithMessage("Term is required")
            .MaximumLength(100).WithMessage("Term must not exceed 100 characters");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(225).WithMessage("Title must not exceed 225 characters");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(100).WithMessage("First name must not exceed 100 characters");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(100).WithMessage("Last name must not exceed 100 characters");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage("Date of birth is required")
            .LessThan(DateTime.UtcNow).WithMessage("Date of birth must be in the past");

        RuleFor(x => x.Mobile)
            .NotEmpty().WithMessage("Mobile is required")
            .MaximumLength(225).WithMessage("Mobile must not exceed 225 characters");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email must be a valid email address")
            .MaximumLength(225).WithMessage("Email must not exceed 225 characters");

        RuleFor(x => x.AmountRequired)
            .GreaterThan(0).WithMessage("Amount required must be greater than 0");
    }
}
