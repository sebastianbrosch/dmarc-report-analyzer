using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V2.Schema;

/// <summary>
/// Specifies the policy action requested by the domain owner for
/// messages that fail DMARC evaluation.
/// </summary>
/// <remarks>
/// These values correspond to the <c>p</c>, <c>sp</c>, and <c>np</c>
/// tags in a DMARC policy record. The action actually applied by the
/// receiving mail server is represented by <see cref="ActionDispositionType"/>.
/// </remarks>
[XmlType("DispositionType")]
public enum DispositionType
{
    /// <summary>
    /// Indicates that the domain owner requests no specific enforcement
    /// action for messages that fail DMARC evaluation.
    /// </summary>
    [XmlEnum("none")]
    None,

    /// <summary>
    /// Indicates that the domain owner requests that messages failing
    /// DMARC evaluation be treated as suspicious, for example by
    /// placing them in a spam or junk folder.
    /// </summary>
    [XmlEnum("quarantine")]
    Quarantine,

    /// <summary>
    /// Indicates that the domain owner requests that messages failing
    /// DMARC evaluation be rejected by the receiving mail server.
    /// </summary>
    [XmlEnum("reject")]
    Reject
}
