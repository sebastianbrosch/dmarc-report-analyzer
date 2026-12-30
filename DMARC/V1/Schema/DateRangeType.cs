using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V1.Schema;

/// <summary>
/// Represents the time range covered by a DMARC aggregate report.
/// </summary>
/// <remarks>
/// The start and end times are serialized as Unix timestamps in seconds.
/// The <see cref="Begin"/> and <see cref="End"/> properties provide
/// access to the corresponding UTC date and time values.
/// </remarks>
[XmlType("DateRangeType")]
public class DateRangeType
{
    /// <summary>
    /// Gets or sets the start of the reporting period, expressed as
    /// the number of seconds since the Unix epoch (January 1, 1970, UTC).
    /// </summary>
    [XmlElement("begin")]
    public long BeginRaw { get; set; }

    /// <summary>
    /// Gets or sets the end of the reporting period, expressed as
    /// the number of seconds since the Unix epoch (January 1, 1970, UTC).
    /// </summary>
    [XmlElement("end")]
    public long EndRaw { get; set; }

    /// <summary>
    /// Gets or sets the start of the reporting period as a UTC date and time.
    /// </summary>
    /// <remarks>
    /// Setting this property updates <see cref="BeginRaw"/> with the
    /// corresponding Unix timestamp in seconds.
    /// Values with <see cref="DateTimeKind.Unspecified"/> are interpreted
    /// as UTC. Local values are converted to UTC.
    /// Subsecond precision is discarded.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when retrieving the value if <see cref="BeginRaw"/> is
    /// outside the supported Unix timestamp range, or when setting
    /// a local date and time that falls outside the supported UTC range.
    /// </exception>
    [XmlIgnore]
    public DateTime Begin
    {
        get => DateTimeOffset.FromUnixTimeSeconds(BeginRaw).UtcDateTime;
        set => BeginRaw = ToUnixTimeSeconds(value);
    }

    /// <summary>
    /// Gets or sets the end of the reporting period as a UTC date and time.
    /// </summary>
    /// <remarks>
    /// Setting this property updates <see cref="EndRaw"/> with the
    /// corresponding Unix timestamp in seconds.
    /// Values with <see cref="DateTimeKind.Unspecified"/> are interpreted
    /// as UTC. Local values are converted to UTC.
    /// Subsecond precision is discarded.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when retrieving the value if <see cref="EndRaw"/> is
    /// outside the supported Unix timestamp range, or when setting
    /// a local date and time that falls outside the supported UTC range.
    /// </exception>
    [XmlIgnore]
    public DateTime End
    {
        get => DateTimeOffset.FromUnixTimeSeconds(EndRaw).UtcDateTime;
        set => EndRaw = ToUnixTimeSeconds(value);
    }

    /// <summary>
    /// Gets the duration of the reporting period.
    /// </summary>
    /// <remarks>
    /// The duration is calculated by subtracting <see cref="Begin"/>
    /// from <see cref="End"/> and may be negative if the end precedes
    /// the start of the reporting period.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown if <see cref="BeginRaw"/> or <see cref="EndRaw"/> is
    /// outside the supported Unix timestamp range.
    /// </exception>
    [XmlIgnore]
    public TimeSpan TimeSpan
    {
        get => End - Begin;
    }

    /// <summary>
    /// Converts the specified date and time to a Unix timestamp in seconds.
    /// </summary>
    /// <param name="value">The date and time to convert.</param>
    /// <returns>The number of seconds since the Unix epoch.</returns>
    /// <remarks>
    /// Values with <see cref="DateTimeKind.Unspecified"/> are interpreted
    /// as UTC. Local values are converted to UTC.
    /// </remarks>
    private static long ToUnixTimeSeconds(DateTime value)
    {
        if (value.Kind == DateTimeKind.Unspecified)
        {
            value = DateTime.SpecifyKind(value, DateTimeKind.Utc);
        }

        return new DateTimeOffset(value).ToUnixTimeSeconds();
    }
}
