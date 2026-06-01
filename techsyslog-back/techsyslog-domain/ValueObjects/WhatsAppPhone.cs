using Techsyslog.Domain.Exceptions;

namespace Techsyslog.Domain.ValueObjects;

public sealed class WhatsAppPhone
{
    public string Value { get; }

    private WhatsAppPhone(string value) => Value = value;

    public static WhatsAppPhone Create(string phone)
    {
        if (!TryCreate(phone, out var result))
            throw new DomainException("Invalid WhatsApp phone number.");

        return result!;
    }

    public static bool TryCreate(string phone, out WhatsAppPhone? result)
    {
        result = null;
        if (string.IsNullOrWhiteSpace(phone))
            return false;

        if (!TryToCanonical(NormalizeDigits(phone), out var canonical))
            return false;

        result = new WhatsAppPhone(canonical);
        return true;
    }

    public static string NormalizeDigits(string phone) =>
        new([.. phone.Where(char.IsDigit)]);

    public string Formatted
    {
        get
        {
            var ddd = Value[2..4];
            var part1 = Value[4..9];
            var part2 = Value[9..13];
            return $"({ddd}) {part1}-{part2}";
        }
    }

    public static string FormatStored(string? canonical)
    {
        if (string.IsNullOrWhiteSpace(canonical))
            return string.Empty;

        return TryCreate(canonical, out var phone) ? phone!.Formatted : canonical;
    }

    private static bool TryToCanonical(string digits, out string canonical)
    {
        canonical = string.Empty;

        if (digits.Length == 11)
            digits = "55" + digits;
        else if (digits.Length == 13 && digits.StartsWith("55", StringComparison.Ordinal))
        {
            // already with country code
        }
        else
            return false;

        if (digits.Length != 13)
            return false;

        var ddd = digits[2..4];
        var local = digits[4..];

        if (local.Length != 9 || local[0] != '9')
            return false;

        if (!int.TryParse(ddd, out var dddNum) || dddNum < 11)
            return false;

        canonical = digits;
        return true;
    }
}
