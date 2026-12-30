using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V2.Schema;

/// <summary>
/// Specifies the possible results of DomainKeys Identified Mail
/// (DKIM) signature verification.
/// </summary>
/// <remarks>
/// The verification results are defined in
/// <see href="https://www.rfc-editor.org/rfc/rfc8601#section-2.7.1">
/// RFC 8601, Section 2.7.1</see>.
/// </remarks>
[XmlType("DKIMResultType")]
public enum DKIMResultType
{
    /// <summary>
    /// Indicates that the message was not signed with DKIM.
    /// </summary>
    [XmlEnum("none")]
    None,

    /// <summary>
    /// Indicates that the DKIM signature was successfully verified.
    /// </summary>
    [XmlEnum("pass")]
    Pass,

    /// <summary>
    /// Indicates that the DKIM signature was acceptable for evaluation
    /// but failed verification.
    /// </summary>
    [XmlEnum("fail")]
    Fail,

    /// <summary>
    /// Indicates that the DKIM signature was considered unacceptable
    /// due to the receiving mail server's local policy.
    /// </summary>
    [XmlEnum("policy")]
    Policy,

    /// <summary>
    /// Indicates that the DKIM signature contained syntax errors or
    /// could not otherwise be processed.
    /// </summary>
    [XmlEnum("neutral")]
    Neutral,

    /// <summary>
    /// Indicates that DKIM verification could not be completed due to
    /// a temporary error, such as a DNS timeout. A subsequent
    /// verification attempt may succeed.
    /// </summary>
    [XmlEnum("temperror")]
    TemporaryError,

    /// <summary>
    /// Indicates that DKIM verification could not be completed due to
    /// a permanent error. A subsequent verification attempt is unlikely
    /// to succeed without corrective action.
    /// </summary>
    [XmlEnum("permerror")]
    PermanentError
}
