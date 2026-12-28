using System.Xml.Serialization;

namespace DMARCReportAnalyzer.DMARC.V2.Schema;

[XmlType("langAttrString")]
public class LangAttrString
{
    [XmlText]
    public string? Value { get; set; }

    [XmlAttribute("lang")]
    public string? Language { get; set; }

    [XmlIgnore]
    public string EffectiveLanguage => Language ?? "en";
}
