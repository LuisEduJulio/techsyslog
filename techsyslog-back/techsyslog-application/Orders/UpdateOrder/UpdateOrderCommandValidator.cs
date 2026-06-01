using FluentValidation;
using Techsyslog.Application.Common;

namespace Techsyslog.Application.Orders.UpdateOrder;
public sealed class UpdateOrderCommandValidator : AbstractValidator<UpdateOrderCommand>
{
    public UpdateOrderCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.WhatsAppPhone)
            .NotEmpty()
            .Must(WhatsAppPhoneValidation.BeValid)
            .WithMessage("Invalid WhatsApp phone number.");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);

        RuleFor(x => x.Items)
            .NotNull()
            .NotEmpty().WithMessage("Order must have at least one item.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(x => x.ProductId).NotEmpty();
            item.RuleFor(x => x.Quantity).GreaterThan(0);
        });

        RuleFor(x => x.DeliveryAddress)
            .NotNull()
            .ChildRules(address =>
            {
                address.RuleFor(x => x.ZipCode).NotEmpty();
                address.RuleFor(x => x.Street).NotEmpty();
                address.RuleFor(x => x.Number).NotEmpty();
                address.RuleFor(x => x.Neighborhood).NotEmpty();
                address.RuleFor(x => x.City).NotEmpty();
                address.RuleFor(x => x.State).NotEmpty().Length(2);
            });
    }
}