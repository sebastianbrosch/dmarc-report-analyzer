using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V1.Schema;

/// <summary>
/// Represents the authentication result of a Sender Policy Framework
/// (SPF) check reported in a DMARC aggregate report.
/// </summary>
/// <remarks>
/// The authentication result reflects SPF verification independently
/// of DMARC identifier alignment.
/// </remarks>
[XmlType("SPFAuthResultType")]
public class SPFAuthResultType
{
    /// <summary>
    /// Gets or sets the domain against which the sending IP address
    /// was evaluated during SPF verification.
    /// </summary>
    [XmlElement("domain")]
    public string? Domain { get; set; }

    /// <summary>
    /// Gets or sets the scope of the domain evaluated during SPF
    /// verification, identifying the SMTP identity used for the check.
    /// </summary>
    /// <remarks>
    /// Although this element is required by
    /// <see href="https://www.rfc-editor.org/rfc/rfc7489#appendix-C">
    /// RFC 7489, Appendix C</see>, this property is nullable to support
    /// aggregate reports from reporting organizations that omit it.
    /// </remarks>
    [XmlElement("scope")]
    public SPFDomainScope? Scope { get; set; }

    /// <summary>
    /// Gets or sets the SPF verification result for the evaluated domain.
    /// </summary>
    [XmlElement("result")]
    public SPFResultType? Result { get; set; }
}
