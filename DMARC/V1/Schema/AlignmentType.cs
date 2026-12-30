using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V1.Schema;

/// <summary>
/// Specifies the alignment mode used to determine whether the
/// authenticated DKIM or SPF domain aligns with the domain in
/// the RFC 5322 From header during DMARC evaluation.
/// </summary>
[XmlType("AlignmentType")]
public enum AlignmentType
{
    /// <summary>
    /// Indicates relaxed alignment, where the authenticated domain
    /// and the domain in the RFC 5322 From header must share the
    /// same organizational domain.
    /// </summary>
    [XmlEnum("r")]
    Relaxed,

    /// <summary>
    /// Indicates strict alignment, where the authenticated domain
    /// must exactly match the domain in the RFC 5322 From header.
    /// </summary>
    [XmlEnum("s")]
    Strict
}
