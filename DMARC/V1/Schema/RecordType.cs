using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V1.Schema;

/// <summary>
/// Represents an aggregated set of messages within a DMARC
/// aggregate report.
/// </summary>
/// <remarks>
/// Contains the source IP address, message count, domain identifiers,
/// authentication results, and DMARC policy evaluation results
/// reported by the receiving mail server.
/// </remarks>
[XmlType("RecordType")]
public class RecordType
{
    /// <summary>
    /// Gets or sets the source IP address, message count, and DMARC
    /// policy evaluation results for the aggregated messages.
    /// </summary>
    [XmlElement("row")]
    public RowType? Row { get; set; }

    /// <summary>
    /// Gets or sets the domain identifiers associated with the
    /// aggregated messages, including the header sender, envelope
    /// sender, and envelope recipient domains.
    /// </summary>
    [XmlElement("identifiers")]
    public IdentifierType? Identifiers { get; set; }

    /// <summary>
    /// Gets or sets the DKIM and SPF authentication results for
    /// the aggregated messages before DMARC identifier alignment
    /// is taken into account.
    /// </summary>
    [XmlElement("auth_results")]
    public AuthResultType? AuthResults { get; set; }
}
