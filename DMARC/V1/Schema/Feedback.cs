using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V1.Schema;

/// <summary>
/// Represents the root element of a DMARC aggregate report.
/// </summary>
/// <remarks>
/// Contains the report version, metadata, published DMARC policy,
/// and aggregated authentication and policy evaluation results.
/// </remarks>
[XmlRoot("feedback", IsNullable = false)]
public class Feedback : IFeedback
{
    /// <summary>
    /// Gets or sets the version of the DMARC aggregate report format.
    /// </summary>
    [XmlElement("version")]
    public decimal? Version { get; set; }

    /// <summary>
    /// Gets or sets the report metadata, including the reporting
    /// organization, contact information, unique report identifier,
    /// and reporting period.
    /// </summary>
    [XmlElement("report_metadata")]
    public ReportMetadataType? ReportMetadata { get; set; }

    /// <summary>
    /// Gets or sets the DMARC policy published by the domain owner
    /// and discovered by the receiving mail server.
    /// </summary>
    [XmlElement("policy_published")]
    public PolicyPublishedType? PolicyPublished { get; set; }

    /// <summary>
    /// Gets or sets the collection of aggregated message records
    /// containing source IP addresses, message counts, identifiers,
    /// authentication results, and DMARC policy evaluation results.
    /// </summary>
    [XmlElement("record")]
    public List<RecordType> Records { get; set; } = [];
}
