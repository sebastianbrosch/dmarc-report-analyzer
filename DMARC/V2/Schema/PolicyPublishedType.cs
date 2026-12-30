using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V2.Schema;

/// <summary>
/// Represents the DMARC policy published by the domain owner and
/// discovered by the receiving mail server.
/// </summary>
/// <remarks>
/// Contains the requested dispositions, identifier alignment modes,
/// policy discovery method, failure reporting options, and testing mode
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
    /// Gets or sets the disposition requested for messages from
    /// non-existent subdomains that fail DMARC evaluation.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>np</c> tag in the DMARC policy record.
    /// If unspecified, the policy defined by <see cref="SubPolicy"/>
    /// applies, falling back to <see cref="Policy"/> if necessary.
    /// </remarks>
    [XmlElement("np")]
    public DispositionType? NonExistentSubPolicy { get; set; }

    /// <summary>
    /// Gets or sets the identifier alignment mode used for DKIM
    /// authentication during DMARC evaluation.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>adkim</c> tag in the DMARC policy record.
    /// The default alignment mode is <see cref="AlignmentType.Relaxed"/>.
    /// </remarks>
    [XmlElement("adkim")]
    public AlignmentType? AlignmentDKIM { get; set; }

    /// <summary>
    /// Gets or sets the identifier alignment mode used for SPF
    /// authentication during DMARC evaluation.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>aspf</c> tag in the DMARC policy record.
    /// The default alignment mode is <see cref="AlignmentType.Relaxed"/>.
    /// </remarks>
    [XmlElement("aspf")]
    public AlignmentType? AlignmentSPF { get; set; }

    /// <summary>
    /// Gets or sets the method used by the receiving mail server
    /// to discover the DMARC policy record.
    /// </summary>
    [XmlElement("discovery_method")]
    public DiscoveryType? DiscoveryMethod { get; set; }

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

    /// <summary>
    /// Gets or sets the testing mode declared by the domain owner
    /// in the DMARC policy record.
    /// </summary>
    /// <remarks>
    /// Corresponds to the <c>t</c> tag in the DMARC policy record.
    /// Testing mode allows the domain owner to request reduced
    /// enforcement of the published DMARC policy.
    /// </remarks>
    [XmlElement("testing")]
    public TestingType? Testing { get; set; }
}
