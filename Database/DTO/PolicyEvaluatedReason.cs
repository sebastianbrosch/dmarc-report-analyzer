namespace DMARCReportAnalyzer.Database.DTO;

/// <summary>
/// Represents a reason for overriding the published DMARC policy.
/// </summary>
/// <remarks>
/// Maps to the <c>policy_evaluated_reason</c> database table.
/// Corresponds to the <c>record/row/policy_evaluated/reason</c> XML element.
/// 
/// The receiving organization may provide one or more reasons explaining
/// why the applied disposition differs from the published DMARC policy.
/// 
/// The composite primary key consists of <see cref="RecordId"/> and <see cref="Sequence"/>.
/// </remarks>
public record PolicyEvaluatedReason
{
    /// <summary>
    /// Gets the database identifier of the associated DMARC record.
    /// </summary>
    /// <remarks>
    /// Serves as a foreign key referencing <see cref="PolicyEvaluated.RecordId"/> and forms part of the composite primary key.
    /// </remarks>
    public long RecordId { get; init; }

    /// <summary>
    /// Gets the position of this override reason within the evaluated policy.
    /// </summary>
    /// <remarks>
    /// Preserves the order of the <c>reason</c> XML elements.
    /// Together with <see cref="RecordId"/>, this value uniquely identifies the override reason.
    /// </remarks>
    public int Sequence { get; init; }

    /// <summary>
    /// Gets the reason for overriding the published DMARC policy.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>type</c> XML element.
    /// The supported values depend on the DMARC report schema version.
    /// </remarks>
    /// <value>
    /// One of the following policy override types:
    /// <list type="bullet">
    /// <item><description>
    /// <c>forwarded</c> - The message was forwarded.
    /// </description></item>
    /// <item><description>
    /// <c>sampled_out</c> - The message was excluded from policy enforcement due to the published policy percentage.
    /// </description></item>
    /// <item><description>
    /// <c>trusted_forwarder</c> - The message was received through a trusted forwarding service.
    /// </description></item>
    /// <item><description>
    /// <c>mailing_list</c> - The message was distributed through a mailing list.
    /// </description></item>
    /// <item><description>
    /// <c>local_policy</c> - The receiving organization applied its own local policy.
    /// </description></item>
    /// <item><description>
    /// <c>policy_test_mode</c> - The published DMARC policy was in testing mode.
    /// </description></item>
    /// <item><description>
    /// <c>other</c> - The policy was overridden for another reason.
    /// </description></item>
    /// </list>
    /// </value>
    public string? Type { get; init; }

    /// <summary>
    /// Gets a human-readable explanation of the policy override.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>comment</c> XML element.
    /// Provides additional information about the reason specified by <see cref="Type"/>.
    /// </remarks>
    /// <value>
    /// The comment provided by the receiving organization or <see langword="null"/> if omitted.
    /// </value>
    public string? Comment { get; init; }

    /// <summary>
    /// Gets the language tag of <see cref="Comment"/>.
    /// </summary>
    /// <remarks>
    /// Corresponds to the optional <c>lang</c> attribute of the <c>comment</c> XML element in DMARC 2.0 reports.
    /// </remarks>
    /// <value>
    /// A language tag such as <c>en</c> or <c>de-DE</c>, or <see langword="null"/> if omitted.
    /// </value>
    public string? CommentLanguage { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="PolicyEvaluatedReason"/> record.
    /// </summary>
    /// <param name="recordId">The database identifier of the associated DMARC record.</param>
    /// <param name="sequence">The position of this override reason within the evaluated policy.</param>
    /// <param name="type">The reason for overriding the published DMARC policy.</param>
    /// <param name="comment">A human-readable explanation of the policy override.</param>
    /// <param name="commentLanguage">The language tag of <see cref="Comment"/>.</param>
    public PolicyEvaluatedReason(long recordId, int sequence, string? type, string? comment, string? commentLanguage)
    {
        this.RecordId = recordId;
        this.Sequence = sequence;
        this.Type = type;
        this.Comment = comment;
        this.CommentLanguage = commentLanguage;
    }
}
