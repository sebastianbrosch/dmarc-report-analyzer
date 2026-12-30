using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V2.Schema;

/// <summary>
/// Specifies the possible results of Sender Policy Framework
/// (SPF) verification.
/// </summary>
/// <remarks>
/// SPF authentication results are described in
/// <see href="https://www.rfc-editor.org/rfc/rfc8601#section-2.7.2">
/// RFC 8601, Section 2.7.2</see>.
/// </remarks>
[XmlType("SPFResultType")]
public enum SPFResultType
{
    /// <summary>
    /// Indicates that no SPF record was found for the evaluated
    /// domain or that no valid domain could be determined.
    /// </summary>
    [XmlEnum("none")]
    None,

    /// <summary>
    /// Indicates that the sending IP address is authorized to send
    /// messages on behalf of the evaluated domain.
    /// </summary>
    [XmlEnum("pass")]
    Pass,

    /// <summary>
    /// Indicates that the sending IP address is explicitly unauthorized
    /// to send messages on behalf of the evaluated domain.
    /// </summary>
    [XmlEnum("fail")]
    Fail,

    /// <summary>
    /// Indicates that the sending IP address is probably unauthorized
    /// to send messages on behalf of the evaluated domain, but the
    /// domain owner has not made a definitive assertion.
    /// </summary>
    [XmlEnum("softfail")]
    SoftFail,

    /// <summary>
    /// Indicates that the SPF verification result was considered
    /// unacceptable due to the receiving mail server's local policy.
    /// </summary>
    [XmlEnum("policy")]
    Policy,

    /// <summary>
    /// Indicates that the domain owner explicitly makes no assertion
    /// about whether the sending IP address is authorized to send
    /// messages on behalf of the evaluated domain.
    /// </summary>
    [XmlEnum("neutral")]
    Neutral,

    /// <summary>
    /// Indicates that SPF verification could not be completed due to
    /// a temporary error, such as a DNS timeout. A subsequent
    /// verification attempt may succeed.
    /// </summary>
    [XmlEnum("temperror")]
    TemporaryError,

    /// <summary>
    /// Indicates that SPF verification could not be completed due to
    /// a permanent error, such as an invalid SPF record. Corrective
    /// action by the domain owner is required.
    /// </summary>
    [XmlEnum("permerror")]
    PermanentError
}
