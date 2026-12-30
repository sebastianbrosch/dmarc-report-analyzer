using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V1.Schema;

/// <summary>
/// Specifies the result of evaluating DKIM or SPF authentication
/// and identifier alignment under DMARC.
/// </summary>
/// <remarks>
/// A successful DMARC evaluation requires at least one authentication
/// mechanism (DKIM or SPF) to pass authentication and satisfy the
/// applicable alignment requirements with the domain in the
/// RFC 5322 From header.
/// </remarks>
[XmlType("DMARCResultType")]
public enum DMARCResultType
{
    /// <summary>
    /// Indicates that the authentication mechanism passed verification
    /// and satisfied the applicable DMARC identifier alignment requirements.
    /// </summary>
    [XmlEnum("pass")]
    Pass,

    /// <summary>
    /// Indicates that the authentication mechanism failed verification
    /// or did not satisfy the applicable DMARC identifier alignment requirements.
    /// </summary>
    [XmlEnum("fail")]
    Fail
}
