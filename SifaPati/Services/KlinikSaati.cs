namespace SifaPati.Services;

public static class KlinikSaati
{
    private static readonly TimeZoneInfo SaatDilimi = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
    public static DateTime Simdi => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, SaatDilimi);
    public static DateOnly Bugun => DateOnly.FromDateTime(Simdi);
}
