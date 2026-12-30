using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V1.Schema;

/// <summary>
/// Represents the domain identifiers associated with messages
/// in a DMARC aggregate report record.
/// </summary>
/// <remarks>
/// These identifiers provide information about the message author,
/// envelope sender, and envelope recipient domains.
/// </remarks>
[XmlType("IdentifierType")]
public class IdentifierType
{
    /// <summary>
    /// Gets or sets the envelope recipient domain specified by the
    /// RFC 5321 RCPT TO command during the SMTP transaction.
    /// </summary>
    [XmlElement("envelope_to")]
    public string? EnvelopeTo { get; set; }

    /// <summary>
    /// Gets or sets the envelope sender domain specified by the
    /// RFC 5321 MAIL FROM command during the SMTP transaction.
    /// </summary>
    [XmlElement("envelope_from")]
    public string? EnvelopeFrom { get; set; }

    /// <summary>
    /// Gets or sets the domain extracted from the RFC 5322 From header,
    /// used as the reference domain for DMARC identifier alignment.
    /// </summary>
    [XmlElement("header_from")]
    public string? HeaderFrom { get; set; }
}
