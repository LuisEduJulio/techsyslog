using FluentValidation;

namespace Techsyslog.Application.Orders.RegisterDelivery;
public sealed class RegisterDeliveryCommandValidator : AbstractValidator<RegisterDeliveryCommand>
{
    public RegisterDeliveryCommandValidator()
    {
        RuleFor(x => x.OrderNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.DeliveredAtUtc).NotEmpty();
    }
}