using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V2.Schema;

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
    /// DMARC policy based on its local policy.
    /// </summary>
    [XmlEnum("local_policy")]
    LocalPolicy,

    /// <summary>
    /// Indicates that the receiving mail server overrode the published
    /// DMARC policy because the message was identified as originating
    /// from a mailing list.
    /// </summary>
    [XmlEnum("mailing_list")]
    MailingList,

    /// <summary>
    /// Indicates that the published DMARC policy was overridden for
    /// a reason not covered by the other defined values.
    /// </summary>
    /// <remarks>
    /// Additional information may be provided through the
    /// <see cref="PolicyOverrideReason.Comment"/> property.
    /// </remarks>
    [XmlEnum("other")]
    Other,

    /// <summary>
    /// Indicates that the receiving mail server modified the requested
    /// disposition because the published DMARC policy was in test mode.
    /// </summary>
    [XmlEnum("policy_test_mode")]
    PolicyTestMode,

    /// <summary>
    /// Indicates that the receiving mail server overrode the published
    /// DMARC policy because the message was received through a
    /// trusted forwarder.
    /// </summary>
    [XmlEnum("trusted_forwarder")]
    TrustedForwarder
}
