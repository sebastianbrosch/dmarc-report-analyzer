using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V2.Schema;

/// <summary>
/// Represents the metadata associated with a DMARC aggregate report.
/// </summary>
/// <remarks>
/// Contains information about the reporting organization, contact
/// details, unique report identifier, reporting period, policy
/// processing errors, and report generation software.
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
    public LangAttrString? ExtraContactInfo { get; set; }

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
    /// Gets or sets an optional human-readable error message describing
    /// an issue encountered while processing the DMARC policy.
    /// </summary>
    [XmlElement("error")]
    public LangAttrString? Error { get; set; }

    /// <summary>
    /// Gets or sets optional information identifying the software
    /// used to generate the DMARC aggregate report.
    /// </summary>
    [XmlElement("generator")]
    public string? Generator { get; set; }
}
