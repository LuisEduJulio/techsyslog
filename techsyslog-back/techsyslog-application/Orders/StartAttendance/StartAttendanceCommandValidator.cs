using FluentValidation;

namespace Techsyslog.Application.Orders.StartAttendance;
public sealed class StartAttendanceCommandValidator : AbstractValidator<StartAttendanceCommand>
{
    public StartAttendanceCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
    }
}