using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V1.Schema;

/// <summary>
/// Represents the DKIM and SPF authentication results reported by
/// the receiving mail server before DMARC identifier alignment
/// is taken into account.
/// </summary>
[XmlType("AuthResultType")]
public class AuthResultType
{
    /// <summary>
    /// Gets or sets the collection of DKIM authentication results
    /// for the signatures associated with the reported messages.
    /// The collection may contain zero or more results.
    /// </summary>
    [XmlElement("dkim")]
    public List<DKIMAuthResultType> DKIM { get; set; } = [];

    /// <summary>
    /// Gets or sets the collection of SPF authentication results
    /// for the reported messages.
    /// The collection must contain at least one result.
    /// </summary>
    [XmlElement("spf")]
    public List<SPFAuthResultType> SPF { get; set; } = [];
}
