using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V1.Schema;

/// <summary>
/// Represents a summary of messages received from a specific
/// source IP address within a DMARC aggregate report record.
/// </summary>
/// <remarks>
/// Contains the source IP address, the number of aggregated messages,
/// and the results of DMARC policy evaluation.
/// </remarks>
[XmlType("RowType")]
public class RowType
{
    /// <summary>
    /// Gets or sets the IPv4 or IPv6 address of the SMTP client
    /// that connected to the receiving mail server.
    /// </summary>
    [XmlElement("source_ip")]
    public string? SourceIP { get; set; }

    /// <summary>
    /// Gets or sets the number of messages received from the source
    /// IP address that share the reported DMARC policy evaluation results.
    /// </summary>
    [XmlElement("count")]
    public int? Count { get; set; }

    /// <summary>
    /// Gets or sets the DMARC policy evaluation results for the
    /// aggregated messages, including the applied disposition,
    /// DKIM and SPF alignment results, and any policy override reasons.
    /// </summary>
    [XmlElement("policy_evaluated")]
    public PolicyEvaluatedType? PolicyEvaluated { get; set; }
}
