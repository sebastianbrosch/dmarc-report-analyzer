using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V1.Schema;

[XmlType("SPFAuthResultType")]
public class SPFAuthResultType
{
    /// <summary>
    /// The checked domain.
    /// </summary>
    [XmlElement("domain")]
    public string? Domain { get; set; }

    /// <summary>
    /// The scope of the checked domain.
    /// </summary>
    /// <remarks>
    /// This field is also marked as optional because there are actual examples where 
    /// this field is omitted even though it is a required field in the RFC 7489.
    /// </remarks>
    [XmlElement("scope")]
    public SPFDomainScope? Scope { get; set; }

    /// <summary>
    /// The SPF verification result.
    /// </summary>
    [XmlElement("result")]
    public SPFResultType? Result { get; set; }
}
