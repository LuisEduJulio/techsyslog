using FluentValidation;

namespace Techsyslog.Application.Orders.RejectOrder;
public sealed class RejectOrderCommandValidator : AbstractValidator<RejectOrderCommand>
{
    public RejectOrderCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
    }
}