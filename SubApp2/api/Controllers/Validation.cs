using System.Globalization;
using System.Text.RegularExpressions;

namespace StudyBookingTool.Controllers;

// Small input checks shared by the controllers.
public static partial class Validation
{
  public const int MinBookingMinutes = 30;
  public const int MaxBookingMinutes = 180;
  public const int MaxTextLength = 100;

  public static bool IsText(string? value) => !string.IsNullOrWhiteSpace(value);

  public static string NormalizeMail(string? value) => value?.Trim().ToLowerInvariant() ?? string.Empty;

  public static bool IsValidMail(string mail) => MailRegex().IsMatch(mail);

  // True only for existing dates on the form YYYY-MM-DD, so "2026-02-30" is rejected.
  public static bool TryParseDate(string? value, out DateOnly date)
  {
    return DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
  }

  // Returns an error message, or null when the date and times are valid.
  public static string? ReservationTimeError(string? date, int startTime, int endTime)
  {
    if (!TryParseDate(date, out var parsed)) return "Date must be on the form YYYY-MM-DD.";

    var today = DateOnly.FromDateTime(DateTime.Today);
    if (parsed < today || parsed > today.AddYears(1)) return "Date must be between today and one year from now.";

    if (startTime < 0 || endTime > 1440) return "Start and end time must be minutes between 0 and 1440.";
    
    if (parsed == today && startTime < (int)DateTime.Now.TimeOfDay.TotalMinutes)
    {
      return "Start time cannot be in the past.";
    }

    var duration = endTime - startTime;
    if (duration < MinBookingMinutes || duration > MaxBookingMinutes)
    {
      return $"A booking must last between {MinBookingMinutes} and {MaxBookingMinutes} minutes.";
    }
    return null;
  }

  [GeneratedRegex(@"^[^\s@]+@[^\s@]+\.[^\s@]+$")]
  private static partial Regex MailRegex();
}
