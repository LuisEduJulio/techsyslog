using FluentValidation;

namespace Techsyslog.Application.Addresses.GetAddressByCep;
public sealed class GetAddressByCepQueryValidator : AbstractValidator<GetAddressByCepQuery>
{
    public GetAddressByCepQueryValidator()
    {
        RuleFor(x => x.ZipCode).NotEmpty();
    }
}