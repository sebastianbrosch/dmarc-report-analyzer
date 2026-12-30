using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V1.Schema;

/// <summary>
/// Specifies the SMTP identity used to determine the domain
/// evaluated during Sender Policy Framework (SPF) verification.
/// </summary>
[XmlType("SPFDomainScope")]
public enum SPFDomainScope
{
    /// <summary>
    /// Indicates that SPF verification was performed using the
    /// domain supplied by the SMTP client in the RFC 5321
    /// HELO or EHLO command.
    /// </summary>
    [XmlEnum("helo")]
    HELO,

    /// <summary>
    /// Indicates that SPF verification was performed using the
    /// envelope sender identity specified by the RFC 5321
    /// MAIL FROM command.
    /// </summary>
    /// <remarks>
    /// If the reverse-path is empty, the MAIL FROM identity is
    /// constructed using the local part <c>postmaster</c> and
    /// the domain supplied in the SMTP HELO or EHLO command.
    /// </remarks>
    [XmlEnum("mfrom")]
    MailFrom
}
