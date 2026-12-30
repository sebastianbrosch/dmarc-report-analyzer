using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V2.Schema;

/// <summary>
/// Represents a text value with an optional language attribute.
/// </summary>
/// <remarks>
/// The text is serialized as the XML element's content, while the
/// language is serialized as the optional <c>lang</c> attribute.
/// If no language is specified, English is assumed.
/// </remarks>
[XmlType("langAttrString")]
public class LangAttrString
{
    /// <summary>
    /// Gets or sets the text content of the XML element.
    /// </summary>
    [XmlText]
    public string? Value { get; set; }

    /// <summary>
    /// Gets or sets the language tag identifying the language of
    /// the text content, or <see langword="null"/> if unspecified.
    /// </summary>
    [XmlAttribute("lang")]
    public string? Language { get; set; }

    /// <summary>
    /// Gets the effective language tag of the text content.
    /// </summary>
    /// <value>
    /// The value of <see cref="Language"/> if specified;
    /// otherwise, <c>en</c> (English).
    /// </value>
    [XmlIgnore]
    public string EffectiveLanguage => Language ?? "en";
}
