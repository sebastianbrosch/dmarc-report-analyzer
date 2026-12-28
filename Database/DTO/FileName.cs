namespace DMARCReportAnalyzer.Database.DTO;

/// <summary>
/// Represents the information extracted from a DMARC aggregate report filename.
/// </summary>
/// <remarks>
/// Maps to the <c>filename</c> database table.
/// 
/// A DMARC aggregate report filename contains the receiving organization's
/// domain, the policy domain, the reporting period and an optional unique
/// identifier. Individual components are separated by an exclamation mark.
/// 
/// The extracted information is stored independently of the metadata
/// contained in the XML document.
/// </remarks>
/// <example>
/// A DMARC aggregate report filename with an optional unique identifier:
/// <code>receiver.example.com!example.org!1704067200!1704153599!12345.xml.gz</code>
/// </example>
public record FileName
{
    /// <summary>
    /// Gets the database identifier of the associated DMARC aggregate report.
    /// </summary>
    /// <remarks>
    /// Serves as both the primary key and a foreign key referencing <see cref="Feedback.Id"/>.
    /// </remarks>
    public long FeedbackId { get; init; }

    /// <summary>
    /// Gets the domain of the organization that received the messages and generated the aggregate report.
    /// </summary>
    /// <remarks>
    /// Corresponds to the first component of the report filename.
    /// Identifies the reporting organization by its domain name.
    /// </remarks>
    /// <example>
    /// <c>receiver.example.com</c>
    /// </example>
    public string Receiver { get; init; }

    /// <summary>
    /// Gets the policy domain for which the aggregate report was generated.
    /// </summary>
    /// <remarks>
    /// Corresponds to the second component of the report filename.
    /// This domain normally corresponds to the domain specified in <see cref="PolicyPublished.Domain"/>.
    /// </remarks>
    /// <example>
    /// <c>example.org</c>
    /// </example>
    public string Domain { get; init; }

    /// <summary>
    /// Gets the beginning of the reporting period.
    /// </summary>
    /// <remarks>
    /// Corresponds to the third component of the report filename.
    /// The original value is expressed as a Unix timestamp in seconds and is converted to Coordinated Universal Time (UTC).
    /// 
    /// Together with <see cref="ReportEnd"/>, this value defines the reporting period specified in the filename.
    /// </remarks>
    public DateTime ReportBegin { get; init; }

    /// <summary>
    /// Gets the end of the reporting period.
    /// </summary>
    /// <remarks>
    /// Corresponds to the fourth component of the report filename.
    /// The original value is expressed as a Unix timestamp in seconds and is converted to Coordinated Universal Time (UTC).
    /// 
    /// Together with <see cref="ReportBegin"/>, this value defines the reporting period specified in the filename.
    /// </remarks>
    public DateTime ReportEnd { get; init; }

    /// <summary>
    /// Gets the optional unique identifier included in the report filename.
    /// </summary>
    /// <remarks>
    /// Corresponds to the optional fifth component of the report filename.
    /// Allows the reporting organization to distinguish multiple reports covering the same policy domain and reporting period.
    /// 
    /// This identifier may differ from the report identifier specified in <see cref="Metadata.ReportId"/>.
    /// </remarks>
    /// <value>
    /// The unique identifier provided by the reporting organization or <see langword="null"/> if omitted.
    /// </value>
    public string? UniqueId { get; init; }

    /// <summary>
    /// Gets the reconstructed filename of the DMARC aggregate report.
    /// </summary>
    /// <remarks>
    /// Contains the filename components separated by exclamation marks, excluding the directory path and file extensions.
    /// </remarks>
    /// <example>
    /// <c>receiver.example.com!example.org!1704067200!1704153599!12345</c>
    /// </example>
    public string Name { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="FileName"/> record.
    /// </summary>
    /// <param name="feedbackId">The database identifier of the associated DMARC aggregate report.</param>
    /// <param name="receiver">The domain of the organization that received the messages and generated the aggregate report.</param>
    /// <param name="domain">The policy domain for which the aggregate report was generated.</param>
    /// <param name="reportBegin">The beginning of the reporting period.</param>
    /// <param name="reportEnd">The end of the reporting period.</param>
    /// <param name="uniqueId">The optional unique identifier included in the report filename.</param>
    /// <param name="name">The reconstructed filename of the DMARC aggregate report.</param>
    public FileName(long feedbackId, string receiver, string domain, DateTime reportBegin, DateTime reportEnd, string? uniqueId, string name)
    {
        this.FeedbackId = feedbackId;
        this.Receiver = receiver;
        this.Domain = domain;
        this.ReportBegin = reportBegin;
        this.ReportEnd = reportEnd;
        this.UniqueId = uniqueId;
        this.Name = name;
    }
}
