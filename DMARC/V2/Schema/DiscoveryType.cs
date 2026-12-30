using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V2.Schema;

/// <summary>
/// Specifies the method used to discover the DMARC policy record
/// applied during DMARC evaluation.
/// </summary>
[XmlType("DiscoveryType")]
public enum DiscoveryType
{
    /// <summary>
    /// Indicates that the DMARC policy was discovered using the
    /// Public Suffix List (PSL) to determine the organizational domain.
    /// </summary>
    [XmlEnum("psl")]
    PSL,

    /// <summary>
    /// Indicates that the DMARC policy was discovered using the
    /// DNS tree walk algorithm, which queries successive parent
    /// domains for a DMARC policy record.
    /// </summary>
    [XmlEnum("treewalk")]
    Treewalk
}
