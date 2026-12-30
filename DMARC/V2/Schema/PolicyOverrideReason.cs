using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V2.Schema;

/// <summary>
/// Represents a reason why the receiving mail server overrode
/// the published DMARC policy.
/// </summary>
/// <remarks>
/// Provides the type of policy override and an optional human-readable
/// explanation of why the receiving mail server applied a disposition
/// different from the one requested by the domain owner.
/// </remarks>
[XmlType("PolicyOverrideReason")]
public class PolicyOverrideReason
{
    /// <summary>
    /// Gets or sets the type of policy override applied by
    /// the receiving mail server.
    /// </summary>
    [XmlElement("type")]
    public PolicyOverrideType? Type { get; set; }

    /// <summary>
    /// Gets or sets an optional human-readable comment providing
    /// additional information about the reason for the policy override.
    /// </summary>
    [XmlElement("comment")]
    public LangAttrString? Comment { get; set; }
}
