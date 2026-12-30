using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V2.Schema;

/// <summary>
/// Represents the results of DMARC policy evaluation for messages
/// in a DMARC aggregate report record.
/// </summary>
/// <remarks>
/// Contains the disposition applied by the receiving mail server,
/// the DKIM and SPF authentication results after identifier alignment,
/// and any reasons for overriding the published DMARC policy.
/// </remarks>
[XmlType("PolicyEvaluatedType")]
public class PolicyEvaluatedType
{
    /// <summary>
    /// Gets or sets the disposition applied by the receiving mail
    /// server as a result of DMARC policy evaluation.
    /// </summary>
    [XmlElement("disposition")]
    public ActionDispositionType? Disposition { get; set; }

    /// <summary>
    /// Gets or sets the DKIM authentication result after applying
    /// the DMARC identifier alignment requirements.
    /// </summary>
    [XmlElement("dkim")]
    public DMARCResultType? DKIM { get; set; }

    /// <summary>
    /// Gets or sets the SPF authentication result after applying
    /// the DMARC identifier alignment requirements.
    /// </summary>
    [XmlElement("spf")]
    public DMARCResultType? SPF { get; set; }

    /// <summary>
    /// Gets or sets the collection of reasons why the receiving
    /// mail server overrode the published DMARC policy.
    /// </summary>
    /// <remarks>
    /// The collection may contain zero or more reasons for applying
    /// a disposition different from the one requested by the domain owner.
    /// </remarks>
    [XmlElement("reason")]
    public List<PolicyOverrideReason> Reasons { get; set; } = [];
}
