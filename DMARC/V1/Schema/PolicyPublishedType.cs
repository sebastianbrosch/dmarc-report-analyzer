using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V1.Schema;

/// <summary>
/// Represents the DMARC policy published by the domain owner and
/// discovered by the receiving mail server.
/// </summary>
/// <remarks>
/// Contains the identifier alignment modes, requested dispositions,
/// policy enforcement percentage, and failure reporting options
/// applicable to the DMARC aggregate report.
/// </remarks>
[XmlType("PolicyPublishedType")]
public class PolicyPublishedType
{
    /// <summary>
    /// Gets or sets the domain at which the DMARC policy record
    /// was discovered.
    /// </summary>
    [XmlElement("domain")]
    public string? Domain { get; set; }

    /// <summary>
    /// Gets or sets the identifier alignment mode used for DKIM
    /// authentication during DMARC evaluation.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>adkim</c> tag in the DMARC policy record.
    /// </remarks>
    [XmlElement("adkim")]
    public AlignmentType? AlignmentDKIM { get; set; }

    /// <summary>
    /// Gets or sets the identifier alignment mode used for SPF
    /// authentication during DMARC evaluation.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>aspf</c> tag in the DMARC policy record.
    /// </remarks>
    [XmlElement("aspf")]
    public AlignmentType? AlignmentSPF { get; set; }

    /// <summary>
    /// Gets or sets the disposition requested for messages from
    /// the domain that fail DMARC evaluation.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>p</c> tag in the DMARC policy record.
    /// </remarks>
    [XmlElement("p")]
    public DispositionType? Policy { get; set; }

    /// <summary>
    /// Gets or sets the disposition requested for messages from
    /// subdomains that fail DMARC evaluation.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>sp</c> tag in the DMARC policy record.
    /// If unspecified, the policy defined by <see cref="Policy"/> applies.
    /// </remarks>
    [XmlElement("sp")]
    public DispositionType? SubPolicy { get; set; }

    /// <summary>
    /// Gets or sets the percentage of messages failing DMARC evaluation
    /// to which the requested disposition should be applied.
    /// </summary>
    /// <value>
    /// A percentage between 0 and 100, inclusive.
    /// </value>
    /// <remarks>
    /// Corresponds to the <c>pct</c> tag in the DMARC policy record.
    /// The default percentage is 100, indicating that the requested
    /// disposition applies to all messages failing DMARC evaluation.
    /// </remarks>
    [XmlElement("pct")]
    public int? Percentage { get; set; }

    /// <summary>
    /// Gets or sets the failure reporting options that determine
    /// when DMARC failure reports are requested.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>fo</c> tag in the DMARC policy record.
    /// Multiple reporting options are separated by colons.
    /// </remarks>
    [XmlElement("fo")]
    public string? FailureOptions { get; set; }
}
