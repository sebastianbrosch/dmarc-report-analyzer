using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V1.Schema;

/// <summary>
/// Specifies the possible policy actions for messages evaluated
/// under DMARC.
/// </summary>
/// <remarks>
/// These values represent both the dispositions requested by the
/// domain owner through the <c>p</c> and <c>sp</c> tags in the DMARC
/// policy record and the disposition actually applied by the receiving
/// mail server.
/// </remarks>
[XmlType("DispositionType")]
public enum DispositionType
{
    /// <summary>
    /// Indicates that no specific DMARC enforcement action is
    /// requested or applied.
    /// </summary>
    [XmlEnum("none")]
    None,

    /// <summary>
    /// Indicates that messages failing DMARC evaluation should be
    /// treated as suspicious, for example by placing them in a
    /// spam or junk folder.
    /// </summary>
    [XmlEnum("quarantine")]
    Quarantine,

    /// <summary>
    /// Indicates that messages failing DMARC evaluation should be
    /// rejected by the receiving mail server.
    /// </summary>
    [XmlEnum("reject")]
    Reject
}
