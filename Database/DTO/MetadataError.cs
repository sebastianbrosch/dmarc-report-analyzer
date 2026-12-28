namespace DMARCReportAnalyzer.Database.DTO;

/// <summary>
/// Represents an error encountered by the reporting organization while processing a DMARC policy.
/// </summary>
/// <remarks>
/// Maps to the <c>metadata_error</c> database table.
/// Corresponds to the <c>report_metadata/error</c> XML element.
/// 
/// DMARC 1.0 reports may contain multiple error messages, whereas DMARC 2.0 reports support a single optional error message.
/// 
/// The composite primary key consists of <see cref="FeedbackId"/> and <see cref="Sequence"/>.
/// </remarks>
public record MetadataError
{
    /// <summary>
    /// Gets the database identifier of the associated DMARC aggregate report.
    /// </summary>
    /// <remarks>
    /// Serves as a foreign key referencing <see cref="Metadata.FeedbackId"/> and forms part of the composite primary key.
    /// </remarks>
    public long FeedbackId { get; init; }

    /// <summary>
    /// Gets the position of this error within the report metadata.
    /// </summary>
    /// <remarks>
    /// Preserves the order of the <c>error</c> XML elements.
    /// Together with <see cref="FeedbackId"/>, this value uniquely identifies the metadata error.
    /// </remarks>
    public int Sequence { get; init; }

    /// <summary>
    /// Gets the error message provided by the reporting organization.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>error</c> XML element.
    /// Describes a problem encountered by the reporting organization while processing the DMARC policy.
    /// </remarks>
    public string Error { get; init; }

    /// <summary>
    /// Gets the language tag of <see cref="Error"/>.
    /// </summary>
    /// <remarks>
    /// Corresponds to the optional <c>lang</c> attribute of the <c>error</c> XML element in DMARC 2.0 reports.
    /// </remarks>
    /// <value>
    /// A language tag such as <c>en</c> or <c>de-DE</c>, or <see langword="null"/> if omitted.
    /// </value>
    public string? ErrorLanguage { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="MetadataError"/> record.
    /// </summary>
    /// <param name="feedbackId">The database identifier of the associated DMARC aggregate report.</param>
    /// <param name="sequence">The position of this error within the report metadata.</param>
    /// <param name="error">The error message provided by the reporting organization.</param>
    /// <param name="errorLanguage">The language tag of <see cref="Error"/>.</param>
    public MetadataError(long feedbackId, int sequence, string error, string? errorLanguage)
    {
        this.FeedbackId = feedbackId;
        this.Sequence = sequence;
        this.Error = error;
        this.ErrorLanguage = errorLanguage;
    }
}
