using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V1.Schema;

/// <summary>
/// Specifies the possible reasons for overriding the published
/// DMARC policy during message evaluation.
/// </summary>
/// <remarks>
/// These values identify circumstances that may affect the execution
/// of the DMARC policy or the disposition applied by the receiving
/// mail server.
/// </remarks>
[XmlType("PolicyOverrideType")]
public enum PolicyOverrideType
{
    /// <summary>
    /// Indicates that the receiving mail server overrode the published
    /// DMARC policy because the message was identified as having
    /// been forwarded.
    /// </summary>
    [XmlEnum("forwarded")]
    Forwarded,

    /// <summary>
    /// Indicates that the message was excluded from full policy
    /// enforcement based on the percentage specified by the
    /// <c>pct</c> tag in the DMARC policy record.
    /// </summary>
    [XmlEnum("sampled_out")]
    SampledOut,

    /// <summary>
    /// Indicates that the receiving mail server overrode the published
    /// DMARC policy because the message was received through a
    /// trusted forwarder.
    /// </summary>
    [XmlEnum("trusted_forwarder")]
    TrustedForwarder,

    /// <summary>
    /// Indicates that the receiving mail server overrode the published
    /// DMARC policy because the message was identified as originating
    /// from a mailing list.
    /// </summary>
    [XmlEnum("mailing_list")]
    MailingList,

    /// <summary>
    /// Indicates that the receiving mail server overrode the published
    /// DMARC policy based on its local policy.
    /// </summary>
    [XmlEnum("local_policy")]
    LocalPolicy,

    /// <summary>
    /// Indicates that the published DMARC policy was overridden for
    /// a reason not covered by the other defined values.
    /// </summary>
    /// <remarks>
    /// Additional information may be provided through the
    /// <see cref="PolicyOverrideReason.Comment"/> property.
    /// </remarks>
    [XmlEnum("other")]
    Other
}
