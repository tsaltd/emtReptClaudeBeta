namespace EmailTracker.Utilities;

public static class DateValueHelper
{
    public static string? NormalizeInternalDate(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return raw;

        var value = raw.Trim();

        if (long.TryParse(value, out var unixTicks))
        {
            // Gmail internal_date is typically milliseconds since the Unix epoch.
            // Some legacy imports may use seconds; normalize both shapes while preserving ISO ordering.
            var epochMs = value.Length >= 13 ? unixTicks : unixTicks * 1000;
            return DateTimeOffset.FromUnixTimeMilliseconds(epochMs).UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ");
        }

        if (DateTimeOffset.TryParse(value, out var dto))
            return dto.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");

        if (DateTime.TryParse(value, out var dt))
            return new DateTimeOffset(dt.ToUniversalTime()).ToString("yyyy-MM-ddTHH:mm:ssZ");

        return raw;
    }

    public static string? NormalizeDateFilterFrom(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;

        if (DateOnly.TryParse(value, out var dateOnly))
            return dateOnly.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ssZ");

        return NormalizeInternalDate(value);
    }

    public static string? NormalizeDateFilterTo(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;

        if (DateOnly.TryParse(value, out var dateOnly))
            return dateOnly.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ssZ");

        return NormalizeInternalDate(value);
    }

    public static bool IsDateInRange(string? rawValue, string? dateFrom, string? dateTo)
    {
        var value = NormalizeInternalDate(rawValue);
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var from = NormalizeDateFilterFrom(dateFrom);
        var to = NormalizeDateFilterTo(dateTo);

        if (!string.IsNullOrWhiteSpace(from) && string.CompareOrdinal(value, from) < 0)
            return false;

        if (!string.IsNullOrWhiteSpace(to) && string.CompareOrdinal(value, to) > 0)
            return false;

        return true;
    }
}
