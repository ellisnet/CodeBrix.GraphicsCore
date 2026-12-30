using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Android.Tests;

/// <summary>
/// The dates in a PDF document. SkiaSharp gives most of them a wrong zone while the local and the UTC date differ, so the
/// library gives it a time for which its zone is right. The zone in the file can be another one then; the moment is right.
/// A PDF file can have a zone of hours and minutes, but SkiaSharp writes whole hours only. So in a zone that is not whole
/// hours there can be a moment close to a change of the clocks for which no such time exists: that date is left out.
/// </summary>
public sealed class PdfDateTests
{
    public static readonly TheoryData<int> Months = new TheoryData<int>(1, 3, 7, 11);

    [Theory]
    [MemberData(nameof(Months))]
    public void a_date_is_the_right_moment_at_every_hour(int month)
    {
        //Arrange
        DateTime[] moments = Enumerable.Range(0, 24 * 9).Select(hour => new DateTime(2026, month, 6, 0, 8, 9, DateTimeKind.Utc).AddHours(hour)).ToArray();

        //Act + Assert
        AssertWritten(moments);
    }

    [Fact]
    public void a_date_near_a_change_of_the_clocks_is_the_right_moment_or_left_out()
    {
        //Arrange
        DateTime[] moments = Enumerable.Range(0, 366 * 48).Select(half => new DateTime(2026, 1, 1, 0, 8, 9, DateTimeKind.Utc).AddMinutes(half * 30))
            .Where(moment => TimeZoneInfo.Local.GetUtcOffset(moment.AddDays(-1.5)) != TimeZoneInfo.Local.GetUtcOffset(moment.AddDays(1.5))).ToArray();
        Assert.SkipWhen(moments.Length == 0, "The clocks of this machine do not change.");

        //Act + Assert
        AssertWritten(moments);
    }

    [Fact]
    public void a_local_date_keeps_its_zone_while_the_local_and_the_UTC_date_are_the_same()
    {
        //Arrange
        DateTime noon = new DateTime(2026, 5, 7, 12, 0, 0, DateTimeKind.Utc).ToLocalTime();
        TimeSpan offset = TimeZoneInfo.Local.GetUtcOffset(noon);
        Assert.SkipWhen(offset.Minutes != 0 || noon.Date != noon.ToUniversalTime().Date, "SkiaSharp cannot write the zone of this machine at that time.");

        //Act + Assert
        Write(noon).Should().Be(new DateTimeOffset(noon));
        Write(noon).Value.Offset.Should().Be(offset);
    }

    [Fact]
    public void the_first_and_the_last_date_do_not_throw()
    {
        //Act
        Action write = () =>
        {
            Write(DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Utc).AddDays(3));
            Write(DateTime.SpecifyKind(DateTime.MaxValue, DateTimeKind.Utc).AddDays(-3));
        };

        //Assert
        write.Should().NotThrow();
    }

    private static void AssertWritten(DateTime[] moments)
    {
        // The moment is what .NET takes the time for: in a few zones ToLocalTime() and back is an hour off when the clocks go back.
        (DateTime Moment, DateTimeOffset? Written)[] dates = moments
            .SelectMany(moment => new[] { moment, moment.ToLocalTime() }).Select(time => (time.ToUniversalTime(), Write(time))).ToArray();

        dates.Where(date => date.Written != null && date.Written.Value.UtcDateTime != date.Moment).Should().BeEmpty();
        dates.Where(date => date.Written == null != CanHaveNoForm(date.Moment)).Should().BeEmpty();
        TestContext.Current.SendDiagnosticMessage("{0} dates, {1} left out", dates.Length, dates.Count(date => date.Written == null));
    }

    // Only in a zone that is not whole hours, less than a day from a change of the clocks, and when no zone that SkiaSharp
    // can write gives the moment.
    private static bool CanHaveNoForm(DateTime moment)
    {
        TimeSpan before = TimeZoneInfo.Local.GetUtcOffset(moment.AddDays(-1)), after = TimeZoneInfo.Local.GetUtcOffset(moment.AddDays(1));
        return before != after && (before.Minutes != 0 || after.Minutes != 0) && Enumerable.Range(-23, 47)
            .SelectMany(zone => new[] { DateTimeKind.Unspecified, DateTimeKind.Utc, DateTimeKind.Local }.Select(kind => (Zone: zone, Time: DateTime.SpecifyKind(moment.AddHours(zone), kind))))
            .All(form => form.Time.ToLocalTime().Hour - form.Time.ToUniversalTime().Hour != form.Zone);
    }

    private static DateTimeOffset? Write(DateTime time)
    {
        using MemoryStream stream = new MemoryStream();
        using (GfxDocument document = GfxDocument.CreatePdf(stream, new GfxDocumentPdfMetadata(72) { Creation = time }))
        {
            document.BeginPage(9, 9);
            document.EndPage();
            document.Close();
        }

        Match date = Regex.Match(Encoding.Latin1.GetString(stream.ToArray()), @"/CreationDate \(D:(\d{14})([+-]\d\d)'(\d\d)'\)");
        if (!date.Success) return null;
        TimeSpan zone = TimeSpan.Parse(date.Groups[2].Value.TrimStart('+') + ":" + date.Groups[3].Value, CultureInfo.InvariantCulture);
        DateTime fields = DateTime.ParseExact(date.Groups[1].Value, "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
        return new DateTimeOffset(DateTime.SpecifyKind(fields - zone, DateTimeKind.Utc)).ToOffset(Math.Abs(zone.TotalHours) <= 14 ? zone : TimeSpan.Zero);
    }
}
