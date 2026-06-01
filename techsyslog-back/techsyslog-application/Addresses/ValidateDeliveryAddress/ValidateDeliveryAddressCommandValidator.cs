using FluentValidation;

namespace Techsyslog.Application.Addresses.ValidateDeliveryAddress;

public sealed class ValidateDeliveryAddressCommandValidator : AbstractValidator<ValidateDeliveryAddressCommand>
{
    public ValidateDeliveryAddressCommandValidator()
    {
        RuleFor(x => x.ZipCode).NotEmpty();
        RuleFor(x => x.Street).NotEmpty();
        RuleFor(x => x.Number).NotEmpty();
        RuleFor(x => x.Neighborhood).NotEmpty();
        RuleFor(x => x.City).NotEmpty();
        RuleFor(x => x.State).NotEmpty().Length(2);
    }
}
