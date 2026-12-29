namespace DMARCReportAnalyzer.DMARC;

/// <summary>
/// Represents the result of a DMARC report import.
/// </summary>
public enum ImportResult
{
    /// <summary>
    /// The report could not be imported.
    /// </summary>
    Failed,

    /// <summary>
    /// The report was successfully imported.
    /// </summary>
    Imported,

    /// <summary>
    /// The report already exists in the database.
    /// </summary>
    Duplicate
}
