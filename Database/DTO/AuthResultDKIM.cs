namespace DMARCReportAnalyzer.Database.DTO;

/// <summary>
/// Represents a DKIM authentication result in a DMARC aggregate report.
/// </summary>
/// <remarks>
/// Maps to the <c>auth_result_dkim</c> database table.
/// Corresponds to the <c>record/auth_results/dkim</c> XML element.
/// 
/// Contains the result of the DomainKeys Identified Mail (DKIM) signature verification performed by the receiving organization.
/// The corresponding DMARC identifier alignment evaluation result is available through <see cref="PolicyEvaluated.DKIM"/>.
/// 
/// A single DMARC record may contain multiple DKIM authentication results because an email message may contain multiple DKIM signatures.
/// 
/// The composite primary key consists of <see cref="RecordId"/> and <see cref="Sequence"/>.
/// </remarks>
public record AuthResultDKIM
{
    /// <summary>
    /// Gets the database identifier of the associated DMARC record.
    /// </summary>
    /// <remarks>
    /// Serves as a foreign key referencing <see cref="Record.Id"/> and forms part of the composite primary key.
    /// </remarks>
    public long RecordId { get; init; }

    /// <summary>
    /// Gets the position of this DKIM authentication result within the associated DMARC record.
    /// </summary>
    /// <remarks>
    /// Preserves the order of the <c>dkim</c> XML elements.
    /// Together with <see cref="RecordId"/>, this value uniquely identifies the DKIM authentication result.
    /// </remarks>
    public int Sequence { get; init; }

    /// <summary>
    /// Gets the signing domain specified by the DKIM <c>d=</c> tag.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>domain</c> XML element.
    /// Identifies the domain that assumes responsibility for the DKIM signature.
    /// 
    /// The signing domain is evaluated for alignment with the RFC5322.From domain
    /// according to the applicable DKIM alignment mode.
    /// </remarks>
    public string Domain { get; init; }

    /// <summary>
    /// Gets the selector specified by the DKIM <c>s=</c> tag.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>selector</c> XML element.
    /// Together with <see cref="Domain"/>, the selector identifies the DNS record containing
    /// the public key used to verify the DKIM signature.
    /// 
    /// The selector is optional in DMARC 1.0 aggregate reports and required in DMARC 2.0 aggregate reports.
    /// </remarks>
    /// <value>
    /// The DKIM selector or <see langword="null"/> if omitted.
    /// </value>
    /// <example>
    /// A selector of <c>mail</c> and a signing domain of <c>example.org</c> identify the DNS record at <c>mail._domainkey.example.org</c>.
    /// </example>
    public string? Selector { get; init; }

    /// <summary>
    /// Gets the DKIM signature verification result.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>result</c> XML element.
    /// Indicates the outcome of verifying the DKIM signature associated with the signing domain and selector.
    /// 
    /// Successful DKIM authentication alone does not guarantee successful DMARC evaluation. 
    /// The signing domain must also align with the RFC5322.From domain for DKIM to satisfy DMARC.
    /// </remarks>
    /// <value>
    /// Possible values are <c>none</c>, <c>pass</c>, <c>fail</c>, <c>policy</c>, <c>neutral</c>, <c>temperror</c> and <c>permerror</c>.
    /// </value>
    public string? Result { get; init; }

    /// <summary>
    /// Gets a human-readable explanation of the DKIM signature verification result.
    /// </summary>
    /// <remarks>
    /// Corresponds to the optional <c>human_result</c> XML element.
    /// May contain additional diagnostic information about DKIM verification issues, 
    /// such as invalid signatures, missing public keys or DNS lookup failures.
    /// </remarks>
    /// <value>
    /// The explanation provided by the receiving organization or <see langword="null"/> if omitted.
    /// </value>
    public string? HumanResult { get; init; }

    /// <summary>
    /// Gets the language tag of <see cref="HumanResult"/>.
    /// </summary>
    /// <remarks>
    /// Corresponds to the optional <c>lang</c> attribute of the <c>human_result</c> XML element in DMARC 2.0 reports.
    /// </remarks>
    /// <value>
    /// A language tag such as <c>en</c> or <c>de-DE</c>, or <see langword="null"/> if omitted.
    /// </value>
    public string? HumanResultLanguage { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthResultDKIM"/> record.
    /// </summary>
    /// <param name="recordId">The database identifier of the associated DMARC record.</param>
    /// <param name="sequence">The position of this DKIM authentication result within the associated DMARC record.</param>
    /// <param name="domain">The signing domain specified by the DKIM <c>d=</c> tag.</param>
    /// <param name="selector">The selector specified by the DKIM <c>s=</c> tag.</param>
    /// <param name="result">The DKIM signature verification result.</param>
    /// <param name="humanResult">A human-readable explanation of the DKIM signature verification result.</param>
    /// <param name="humanResultLanguage">The language tag of <see cref="HumanResult"/>.</param>
    public AuthResultDKIM(long recordId, int sequence, string domain, string? selector, string? result, string? humanResult, string? humanResultLanguage)
    {
        this.RecordId = recordId;
        this.Sequence = sequence;
        this.Domain = domain;
        this.Selector = selector;
        this.Result = result;
        this.HumanResult = humanResult;
        this.HumanResultLanguage = humanResultLanguage;
    }
}
