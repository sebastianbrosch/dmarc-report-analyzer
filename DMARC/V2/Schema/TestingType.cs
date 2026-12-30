using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V2.Schema;

/// <summary>
/// Specifies whether the published DMARC policy is in testing mode.
/// </summary>
/// <remarks>
/// Corresponds to the <c>t</c> tag in the DMARC policy record.
/// Testing mode allows the domain owner to request reduced enforcement
/// of the published DMARC policy.
/// </remarks>
[XmlType("TestingType")]
public enum TestingType
{
    /// <summary>
    /// Indicates that testing mode is disabled and the published
    /// DMARC policy should be applied as specified.
    /// </summary>
    [XmlEnum("n")]
    No,

    /// <summary>
    /// Indicates that testing mode is enabled and the receiving
    /// mail server is requested to apply a less restrictive
    /// disposition than the published DMARC policy specifies.
    /// </summary>
    [XmlEnum("y")]
    Yes
}
