namespace DMARCReportAnalyzer.Database.DTO;

/// <summary>
/// Represents the outcome of the DMARC policy evaluation for a group of messages.
/// </summary>
/// <remarks>
/// Maps to the <c>policy_evaluated</c> database table.
/// Corresponds to the <c>record/row/policy_evaluated</c> XML element.
/// 
/// Contains the disposition applied by the receiving organization
/// and the results of the DKIM and SPF identifier alignment evaluations.
/// DMARC evaluation passes if at least one of these evaluations passes.
/// </remarks>
public record PolicyEvaluated
{
    /// <summary>
    /// Gets the database identifier of the associated DMARC record.
    /// </summary>
    /// <remarks>
    /// Serves as both the primary key and a foreign key referencing <see cref="Record.Id"/>.
    /// </remarks>
    public long RecordId { get; init; }

    /// <summary>
    /// Gets the disposition applied by the receiving organization.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>disposition</c> XML element.
    /// The applied disposition may differ from the policy requested by the domain owner in <see cref="PolicyPublished"/>.
    /// 
    /// Reasons for overriding the published policy are represented by <see cref="PolicyEvaluatedReason"/>.
    /// </remarks>
    /// <value>
    /// Possible values are <c>none</c>, <c>quarantine</c> and <c>reject</c>.
    /// DMARC 2.0 additionally supports <c>pass</c>.
    /// </value>
    public string? Disposition { get; init; }

    /// <summary>
    /// Gets the DKIM identifier alignment evaluation result for DMARC.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>dkim</c> XML element.
    /// A successful evaluation requires at least one valid DKIM signature
    /// whose signing domain is aligned with the RFC5322.From domain according to the applicable DKIM alignment mode.
    /// 
    /// Individual DKIM signature verification results are represented by <see cref="AuthResultDKIM"/>.
    /// </remarks>
    /// <value>
    /// <c>pass</c> if at least one valid DKIM signature is aligned with the RFC5322.From domain; otherwise, <c>fail</c>.
    /// </value>
    public string? DKIM { get; init; }

    /// <summary>
    /// Gets the SPF identifier alignment evaluation result for DMARC.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>spf</c> XML element.
    /// A successful evaluation requires SPF authentication to pass for a domain aligned with the RFC5322.From domain 
    /// according to the applicable SPF alignment mode.
    /// 
    /// Individual SPF authentication results are represented by <see cref="AuthResultSPF"/>.
    /// </remarks>
    /// <value>
    /// <c>pass</c> if SPF authentication passes for an aligned domain; otherwise, <c>fail</c>.
    /// </value>
    public string? SPF { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="PolicyEvaluated"/> record.
    /// </summary>
    /// <param name="recordId">The database identifier of the associated DMARC record.</param>
    /// <param name="disposition">The disposition applied by the receiving organization.</param>
    /// <param name="dkim">The DKIM identifier alignment evaluation result for DMARC.</param>
    /// <param name="spf">The SPF identifier alignment evaluation result for DMARC.</param>
    public PolicyEvaluated(long recordId, string? disposition, string? dkim, string? spf)
    {
        this.RecordId = recordId;
        this.Disposition = disposition;
        this.DKIM = dkim;
        this.SPF = spf;
    }
}
