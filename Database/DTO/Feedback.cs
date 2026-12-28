namespace DMARCReportAnalyzer.Database.DTO;

/// <summary>
/// Represents an imported DMARC aggregate report.
/// </summary>
/// <remarks>
/// Maps to the <c>feedback</c> database table.
/// Corresponds to the <c>feedback</c> XML root element.
/// 
/// Contains the XML representation of the report, information about the import process, 
/// the report and schema versions, and optional information about the email containing the report.
/// 
/// Serves as the parent entity for the associated filename, metadata, published policy and individual report records.
/// </remarks>
public record Feedback
{
    /// <summary>
    /// Gets the database identifier of the imported DMARC aggregate report.
    /// </summary>
    /// <remarks>
    /// Serves as the primary key of the <c>feedback</c> database table.
    /// This identifier is independent of the report identifier assigned by the reporting organization.
    /// </remarks>
    public long Id { get; init; }

    /// <summary>
    /// Gets the XML representation of the imported DMARC aggregate report.
    /// </summary>
    /// <remarks>
    /// Contains the complete XML document, including elements and attributes
    /// that may not be represented in the relational database structure.
    /// Allows the report to be inspected or reprocessed at a later time.
    /// </remarks>
    public string Data { get; init; }

    /// <summary>
    /// Gets the date and time when the report was imported into the database.
    /// </summary>
    /// <remarks>
    /// Represents the local date and time of the import operation.
    /// This timestamp is independent of the reporting period and the date and time specified in the email containing the report.
    /// </remarks>
    public DateTime Created { get; init; }

    /// <summary>
    /// Gets the email address of the sender of the report message.
    /// </summary>
    /// <remarks>
    /// Extracted from the <c>From</c> header of the email containing the DMARC aggregate report.
    /// This address may differ from the contact email address specified in <see cref="Metadata.Email"/>.
    /// </remarks>
    /// <value>
    /// The sender's email address or <see langword="null"/> if the report was imported without an associated email.
    /// </value>
    public string? Sender { get; init; }

    /// <summary>
    /// Gets the date and time specified in the email's Date header.
    /// </summary>
    /// <remarks>
    /// Extracted from the <c>Date</c> header of the email containing the DMARC aggregate report.
    /// This timestamp represents the origination date declared by the sender and may differ from the actual delivery time.
    /// </remarks>
    /// <value>
    /// The date and time declared by the sender or <see langword="null"/> if the report was imported without an associated email.
    /// </value>
    public DateTime? Received { get; init; }

    /// <summary>
    /// Gets the message identifier of the email containing the report.
    /// </summary>
    /// <remarks>
    /// Extracted from the <c>Message-ID</c> header of the email.
    /// Identifies the email message independently of the DMARC aggregate report it contains.
    /// </remarks>
    /// <value>
    /// The message identifier or <see langword="null"/> if unavailable.
    /// </value>
    public string? MessageId { get; init; }

    /// <summary>
    /// Gets the report version declared in the XML document.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>version</c> XML element.
    /// This value represents the version declared by the reporting organization and may differ from <see cref="SchemaVersion"/>.
    /// </remarks>
    /// <value>
    /// The declared report version or <see langword="null"/> if omitted from the report.
    /// </value>
    public string? Version { get; init; }

    /// <summary>
    /// Gets the XML schema version detected by the application.
    /// </summary>
    /// <remarks>
    /// Identifies the XML schema used to deserialize the report.
    /// The application determines the schema version using the XML namespace of the root element, independently of the declared <see cref="Version"/>.
    /// </remarks>
    /// <value>
    /// <c>1</c> for the DMARC 1.0 report schema or
    /// <c>2</c> for the DMARC 2.0 report schema.
    /// </value>
    public int SchemaVersion { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Feedback"/> record.
    /// </summary>
    /// <param name="id">The database identifier of the imported DMARC aggregate report.</param>
    /// <param name="data">The XML representation of the imported DMARC aggregate report.</param>
    /// <param name="created">The date and time when the report was imported into the database.</param>
    /// <param name="sender">The email address of the sender of the report message.</param>
    /// <param name="received">The date and time specified in the email's Date header.</param>
    /// <param name="messageId">The message identifier of the email containing the report.</param>
    /// <param name="version">The report version declared in the XML document.</param>
    /// <param name="schemaVersion">The XML schema version detected by the application.</param>
    public Feedback(long id, string data, DateTime created, string? sender, DateTime? received, string? messageId, string? version, int schemaVersion)
    {
        this.Id = id;
        this.Data = data;
        this.Created = created;
        this.Sender = sender;
        this.Received = received;
        this.MessageId = messageId;
        this.Version = version;
        this.SchemaVersion = schemaVersion;
    }
}
