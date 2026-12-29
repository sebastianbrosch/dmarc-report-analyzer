namespace DMARCReportAnalyzer.Database.DTO;

/// <summary>
/// Represents the DMARC policy published by the domain owner,
/// as reported by the receiving organization.
/// </summary>
/// <remarks>
/// Maps to the <c>policy_published</c> database table.
/// Corresponds to the <c>policy_published</c> XML element.
/// 
/// Supports both DMARC 1.0 and DMARC 2.0 aggregate reports.
/// Optional properties may be <see langword="null"/> if the corresponding
/// element is omitted or unsupported by the report schema.
/// </remarks>
public record PolicyPublished
{
    /// <summary>
    /// Gets the database identifier of the associated DMARC aggregate report.
    /// </summary>
    /// <remarks>
    /// Serves as both the primary key and a foreign key referencing <see cref="Feedback.Id"/>.
    /// </remarks>
    public long FeedbackId { get; init; }

    /// <summary>
    /// Gets the domain at which the DMARC policy record was found.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>domain</c> XML element.
    /// </remarks>
    public string Domain { get; init; }

    /// <summary>
    /// Gets the DKIM identifier alignment mode.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>adkim</c> XML element.
    /// Determines how the DKIM signing domain is aligned with the RFC5322.From domain.
    /// </remarks>
    /// <value>
    /// <c>r</c> for relaxed alignment, <c>s</c> for strict alignment,
    /// or <see langword="null"/> if omitted.
    /// </value>        
    public string? AlignmentDKIM { get; init; }

    /// <summary>
    /// Gets the SPF identifier alignment mode.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>aspf</c> XML element.
    /// Determines how the SPF-authenticated domain is aligned with the RFC5322.From domain.
    /// </remarks>
    /// <value>
    /// <c>r</c> for relaxed alignment, <c>s</c> for strict alignment,
    /// or <see langword="null"/> if omitted.
    /// </value>
    public string? AlignmentSPF { get; init; }

    /// <summary>
    /// Gets the policy requested for messages from the domain that fail DMARC evaluation.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>p</c> XML element.
    /// The receiving organization may override the requested policy.
    /// The applied disposition is available through <see cref="PolicyEvaluated.Disposition"/>.
    /// </remarks>
    /// <value>
    /// Possible values are <c>none</c>, <c>quarantine</c> and <c>reject</c>.
    /// </value>
    public string? Policy { get; init; }

    /// <summary>
    /// Gets the policy requested for messages from subdomains that fail DMARC evaluation.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>sp</c> XML element. If no separate subdomain policy is published, 
    /// the policy specified by <see cref="Policy"/> applies unless a more specific policy takes precedence.
    /// </remarks>
    /// <value>
    /// Possible values are <c>none</c>, <c>quarantine</c>, <c>reject</c> or <see langword="null"/> if omitted.
    /// </value>
    public string? SubPolicy { get; init; }

    /// <summary>
    /// Gets the policy requested for messages from non-existent subdomains that fail DMARC evaluation.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>np</c> XML element in DMARC 2.0 reports.
    /// If no separate policy is published, the applicable subdomain policy is used.
    /// </remarks>
    /// <value>
    /// Possible values are <c>none</c>, <c>quarantine</c>, <c>reject</c> or <see langword="null"/> if omitted.
    /// </value>
    public string? NonExistentPolicy { get; init; }

    /// <summary>
    /// Gets the percentage of messages subject to the published policy.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>pct</c> XML element in DMARC 1.0 reports.
    /// This element is no longer defined in the DMARC 2.0 report schema.
    /// </remarks>
    /// <value>
    /// An integer between 0 and 100, inclusive, or <see langword="null"/> if unavailable.
    /// </value>
    public int? Percentage { get; init; }

    /// <summary>
    /// Gets the method used to discover the published DMARC policy.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>discovery_method</c> XML element in DMARC 2.0 reports.
    /// </remarks>
    /// <value>
    /// <c>psl</c> for Public Suffix List-based discovery, <c>treewalk</c> for DNS tree walk-based discovery, 
    /// or <see langword="null"/> if omitted.
    /// </value>
    public string? DiscoveryMethod { get; init; }

    /// <summary>
    /// Gets the failure reporting options specified by the domain owner.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>fo</c> XML element.
    /// Specifies the conditions under which individual authentication failure reports are requested.
    /// </remarks>
    /// <value>
    /// A colon-separated list of failure reporting options (<c>0</c>, <c>1</c>, <c>d</c> or <c>s</c>), or <see langword="null"/> if omitted.
    /// </value>
    public string? FailureOptions { get; init; }

    /// <summary>
    /// Gets the testing mode declared in the published DMARC policy.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>testing</c> XML element in DMARC 2.0 reports.
    /// Indicates whether the domain owner declared that the published policy is being tested.
    /// </remarks>
    /// <value>
    /// <c>y</c> if testing mode is enabled, <c>n</c> if disabled, or <see langword="null"/> if omitted.
    /// </value>
    public string? Testing { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="PolicyPublished"/> record.
    /// </summary>
    /// <param name="feedbackId">The database identifier of the associated DMARC aggregate report.</param>
    /// <param name="domain">The domain at which the DMARC policy record was found.</param>
    /// <param name="alignmentDKIM">The DKIM identifier alignment mode.</param>
    /// <param name="alignmentSPF">The SPF identifier alignment mode.</param>
    /// <param name="policy">The policy requested for messages from the domain that fail DMARC evaluation.</param>
    /// <param name="subPolicy">The policy requested for messages from subdomains that fail DMARC evaluation.</param>
    /// <param name="nonExistentPolicy">The policy requested for messages from non-existent subdomains that fail DMARC evaluation.</param>
    /// <param name="percentage">The percentage of messages subject to the published policy.</param>
    /// <param name="discoveryMethod">The method used to discover the published DMARC policy.</param>
    /// <param name="failureOptions">The failure reporting options specified by the domain owner.</param>
    /// <param name="testing">The testing mode declared in the published DMARC policy.</param>
    public PolicyPublished(long feedbackId, string domain, string? alignmentDKIM, string? alignmentSPF, string? policy, string? subPolicy, string? nonExistentPolicy, int? percentage, string? discoveryMethod, string? failureOptions, string? testing)
    {
        this.FeedbackId = feedbackId;
        this.Domain = domain;
        this.AlignmentDKIM = alignmentDKIM;
        this.AlignmentSPF = alignmentSPF;
        this.Policy = policy;
        this.SubPolicy = subPolicy;
        this.NonExistentPolicy = nonExistentPolicy;
        this.Percentage = percentage;
        this.DiscoveryMethod = discoveryMethod;
        this.FailureOptions = failureOptions;
        this.Testing = testing;
    }
}
