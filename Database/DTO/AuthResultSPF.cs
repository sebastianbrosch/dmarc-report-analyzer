namespace DMARCReportAnalyzer.Database.DTO;

/// <summary>
/// Represents an SPF authentication result in a DMARC aggregate report.
/// </summary>
/// <remarks>
/// Maps to the <c>auth_result_spf</c> database table.
/// Corresponds to the <c>record/auth_results/spf</c> XML element.
/// 
/// Contains the result of the Sender Policy Framework (SPF) authentication performed by the receiving organization.
/// The corresponding DMARC identifier alignment evaluation result is available through <see cref="PolicyEvaluated.SPF"/>.
/// 
/// The composite primary key consists of <see cref="RecordId"/> and <see cref="Sequence"/>.
/// </remarks>
public record AuthResultSPF
{
    /// <summary>
    /// Gets the database identifier of the associated DMARC record.
    /// </summary>
    /// <remarks>
    /// Serves as a foreign key referencing <see cref="Record.Id"/> and forms part of the composite primary key.
    /// </remarks>
    public long RecordId { get; init; }

    /// <summary>
    /// Gets the position of this SPF authentication result within the associated DMARC record.
    /// </summary>
    /// <remarks>
    /// Preserves the order of the <c>spf</c> XML elements.
    /// Together with <see cref="RecordId"/>, this value uniquely identifies the SPF authentication result.
    /// </remarks>
    public int Sequence { get; init; }

    /// <summary>
    /// Gets the domain evaluated during SPF authentication.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>domain</c> XML element.
    /// Identifies the domain whose SPF policy was evaluated against the IP address of the connecting mail server.
    /// 
    /// The SMTP identity from which the domain was obtained is specified by <see cref="Scope"/>.
    /// </remarks>
    public string Domain { get; init; }

    /// <summary>
    /// Gets the SMTP identity evaluated during SPF authentication.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>scope</c> XML element.
    /// DMARC 1.0 supports both the HELO and MAIL FROM identities, whereas DMARC 2.0 supports only the MAIL FROM identity.
    /// </remarks>
    /// <value>
    /// <c>helo</c> for the SMTP HELO or EHLO identity, <c>mfrom</c> for the SMTP MAIL FROM identity, or <see langword="null"/> if omitted.
    /// </value>
    public string? Scope { get; init; }

    /// <summary>
    /// Gets the SPF authentication result.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>result</c> XML element.
    /// Indicates the outcome of evaluating the SPF policy of <see cref="Domain"/> against the connecting mail server's IP address.
    /// 
    /// Successful SPF authentication alone does not guarantee successful DMARC evaluation. 
    /// The authenticated domain must also align with the RFC5322.From domain.
    /// </remarks>
    /// <value>
    /// Possible values are <c>none</c>, <c>neutral</c>, <c>pass</c>, <c>fail</c>, <c>softfail</c>, <c>temperror</c> and <c>permerror</c>.
    /// DMARC 2.0 additionally supports <c>policy</c>.
    /// </value>
    public string? Result { get; init; }

    /// <summary>
    /// Gets a human-readable explanation of the SPF authentication result.
    /// </summary>
    /// <remarks>
    /// Corresponds to the optional <c>human_result</c> XML element in DMARC 2.0 reports.
    /// May contain additional diagnostic information about SPF authentication issues, such as malformed
    /// SPF records or invalid DNS responses.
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
    /// Initializes a new instance of the <see cref="AuthResultSPF"/> record.
    /// </summary>
    /// <param name="recordId">The database identifier of the associated DMARC record.</param>
    /// <param name="sequence">The position of this SPF authentication result within the associated DMARC record.</param>
    /// <param name="domain">The domain evaluated during SPF authentication.</param>
    /// <param name="scope">The SMTP identity evaluated during SPF authentication.</param>
    /// <param name="result">The SPF authentication result.</param>
    /// <param name="humanResult">A human-readable explanation of the SPF authentication result.</param>
    /// <param name="humanResultLanguage">The language tag of <see cref="HumanResult"/>.</param>
    public AuthResultSPF(long recordId, int sequence, string domain, string? scope, string? result, string? humanResult, string? humanResultLanguage)
    {
        this.RecordId = recordId;
        this.Sequence = sequence;
        this.Domain = domain;
        this.Scope = scope;
        this.Result = result;
        this.HumanResult = humanResult;
        this.HumanResultLanguage = humanResultLanguage;
    }
}
