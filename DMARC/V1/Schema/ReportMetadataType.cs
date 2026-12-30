using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V1.Schema;

/// <summary>
/// Represents the metadata associated with a DMARC aggregate report.
/// </summary>
/// <remarks>
/// Contains information about the reporting organization, contact
/// details, unique report identifier, reporting period, and policy
/// processing errors.
/// </remarks>
[XmlType("ReportMetadataType")]
public class ReportMetadataType
{
    /// <summary>
    /// Gets or sets the name of the organization that generated
    /// the DMARC aggregate report.
    /// </summary>
    [XmlElement("org_name")]
    public string? Organization { get; set; }

    /// <summary>
    /// Gets or sets the email address used to contact the reporting
    /// organization regarding the DMARC aggregate report.
    /// </summary>
    [XmlElement("email")]
    public string? Email { get; set; }

    /// <summary>
    /// Gets or sets additional contact information provided by
    /// the reporting organization.
    /// </summary>
    [XmlElement("extra_contact_info")]
    public string? ExtraContactInfo { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier assigned to the DMARC
    /// aggregate report by the reporting organization.
    /// </summary>
    [XmlElement("report_id")]
    public string? ReportId { get; set; }

    /// <summary>
    /// Gets or sets the UTC time range covered by the messages
    /// included in the DMARC aggregate report.
    /// </summary>
    [XmlElement("date_range")]
    public DateRangeType? DateRange { get; set; }

    /// <summary>
    /// Gets or sets the collection of human-readable error messages
    /// describing issues encountered while processing the DMARC policy.
    /// The collection may contain zero or more error messages.
    /// </summary>
    [XmlElement("error")]
    public List<string> Errors { get; set; } = [];
}
