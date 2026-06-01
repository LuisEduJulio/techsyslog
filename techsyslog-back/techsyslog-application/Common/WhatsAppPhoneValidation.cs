using Techsyslog.Domain.ValueObjects;

namespace Techsyslog.Application.Common;

public static class WhatsAppPhoneValidation
{
    public static bool BeValid(string? phone) =>
        !string.IsNullOrWhiteSpace(phone) && WhatsAppPhone.TryCreate(phone, out _);
}
