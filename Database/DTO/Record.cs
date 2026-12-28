namespace DMARCReportAnalyzer.Database.DTO;

/// <summary>
/// Represents a group of messages with common characteristics in a DMARC aggregate report.
/// </summary>
/// <remarks>
/// Maps to the <c>record</c> database table.
/// Corresponds to the <c>record</c> XML element.
/// 
/// Contains the source IP address, message count and domain identifiers
/// reported by the receiving organization. The evaluated policy and 
/// individual authentication results are stored in separate tables.
/// </remarks>
public record Record
{
    /// <summary>
    /// Gets the database identifier of the record.
    /// </summary>
    /// <remarks>
    /// Serves as the primary key and identifies the record associated with the evaluated policy and authentication results.
    /// </remarks>
    public long Id { get; init; }

    /// <summary>
    /// Gets the database identifier of the associated DMARC aggregate report.
    /// </summary>
    /// <remarks>
    /// Serves as a foreign key referencing <see cref="Feedback.Id"/>.
    /// </remarks>
    public long FeedbackId { get; init; }

    /// <summary>
    /// Gets the IP address of the connecting mail server.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>row/source_ip</c> XML element.
    /// Identifies the mail server from which the reporting organization received the messages represented by this record.
    /// </remarks>
    /// <value>
    /// An IPv4 or IPv6 address.
    /// </value>
    public string SourceIp { get; init; }

    /// <summary>
    /// Gets the number of messages represented by this record.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>row/count</c> XML element.
    /// A single record may represent multiple messages with the same
    /// reported characteristics and policy evaluation results.
    /// </remarks>
    public int Count { get; init; }

    /// <summary>
    /// Gets the envelope recipient domain (RFC5321.RcptTo).
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>identifiers/envelope_to</c> XML element.
    /// Identifies the recipient domain specified by the SMTP <c>RCPT TO</c> command.
    /// </remarks>
    /// <value>
    /// The envelope recipient domain or <see langword="null"/> if omitted from the report.
    /// </value>
    public string? EnvelopeTo { get; init; }

    /// <summary>
    /// Gets the envelope sender domain (RFC5321.MailFrom).
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>identifiers/envelope_from</c> XML element.
    /// Identifies the sender domain specified by the SMTP <c>MAIL FROM</c> command.
    /// 
    /// The envelope sender domain is normally used for SPF authentication and may differ from <see cref="HeaderFrom"/>.
    /// </remarks>
    /// <value>
    /// The envelope sender domain, an empty string if explicitly reported as empty, 
    /// or <see langword="null"/> if omitted from the report.
    /// </value>
    public string? EnvelopeFrom { get; init; }

    /// <summary>
    /// Gets the author domain extracted from the From header (RFC5322.From).
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>identifiers/header_from</c> XML element.
    /// Identifies the domain used for DMARC policy discovery and
    /// identifier alignment with the DKIM signing domain and the SPF-authenticated domain.
    /// 
    /// This element is required in both DMARC 1.0 and DMARC 2.0 aggregate reports.
    /// </remarks>
    public string HeaderFrom { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Record"/> record.
    /// </summary>
    /// <param name="id">The database identifier of the record.</param>
    /// <param name="feedbackId">The database identifier of the associated DMARC aggregate report.</param>
    /// <param name="sourceIp">The IP address of the connecting mail server.</param>
    /// <param name="count">The number of messages represented by this record.</param>
    /// <param name="envelopeTo">The envelope recipient domain (RFC5321.RcptTo).</param>
    /// <param name="envelopeFrom">The envelope sender domain (RFC5321.MailFrom).</param>
    /// <param name="headerFrom">The author domain extracted from the From header (RFC5322.From).</param>
    public Record(long id, long feedbackId, string sourceIp, int count, string? envelopeTo, string? envelopeFrom, string headerFrom)
    {
        this.Id = id;
        this.FeedbackId = feedbackId;
        this.SourceIp = sourceIp;
        this.Count = count;
        this.EnvelopeTo = envelopeTo;
        this.EnvelopeFrom = envelopeFrom;
        this.HeaderFrom = headerFrom;
    }
}
