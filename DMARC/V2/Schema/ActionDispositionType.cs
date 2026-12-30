using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V2.Schema;

/// <summary>
/// Specifies the disposition applied by the receiving mail server
/// to messages represented by a DMARC aggregate report record.
/// </summary>
[XmlType("ActionDispositionType")]
public enum ActionDispositionType
{
    /// <summary>
    /// Indicates that no DMARC enforcement action was taken.
    /// </summary>
    [XmlEnum("none")]
    None,

    /// <summary>
    /// Indicates that the messages passed DMARC evaluation
    /// under an enforcing DMARC policy.
    /// </summary>
    [XmlEnum("pass")]
    Pass,

    /// <summary>
    /// Indicates that the messages failed DMARC evaluation
    /// and were marked for quarantine.
    /// </summary>
    [XmlEnum("quarantine")]
    Quarantine,

    /// <summary>
    /// Indicates that the messages failed DMARC evaluation
    /// and were marked for rejection.
    /// </summary>
    [XmlEnum("reject")]
    Reject
}
