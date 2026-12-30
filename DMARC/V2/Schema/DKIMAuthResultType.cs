using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V2.Schema;

/// <summary>
/// Represents the authentication result of a DomainKeys Identified Mail
/// (DKIM) signature reported in a DMARC aggregate report.
/// </summary>
/// <remarks>
/// The authentication result reflects DKIM signature verification
/// independently of DMARC identifier alignment.
/// </remarks>
[XmlType("DKIMAuthResultType")]
public class DKIMAuthResultType
{
    /// <summary>
    /// Gets or sets the signing domain specified by the <c>d</c> tag
    /// in the DKIM signature.
    /// </summary>
    [XmlElement("domain")]
    public string? Domain { get; set; }

    /// <summary>
    /// Gets or sets the selector specified by the <c>s</c> tag
    /// in the DKIM signature, used to locate the public key in DNS.
    /// </summary>
    [XmlElement("selector")]
    public string? Selector { get; set; }

    /// <summary>
    /// Gets or sets the DKIM signature verification result.
    /// </summary>
    [XmlElement("result")]
    public DKIMResultType? Result { get; set; }

    /// <summary>
    /// Gets or sets additional human-readable information about the
    /// DKIM verification result, such as diagnostic information from
    /// the <c>Authentication-Results</c> header.
    /// </summary>
    [XmlElement("human_result")]
    public LangAttrString? HumanResult { get; set; }
}
