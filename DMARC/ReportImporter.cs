using DMARCReportAnalyzer.Decompression;
using MimeKit;
using Serilog;
using System.Data;
using System.Data.Common;
using System.Xml;

namespace DMARCReportAnalyzer.DMARC;

/// <summary>
/// Provides functionality for importing DMARC aggregate reports.
/// </summary>
/// <param name="connection">The database connection used to store reports.</param>
public class ReportImporter(IDbConnection connection)
{
    /// <summary>
    /// Imports a DMARC aggregate report from an XML, GZIP or ZIP file.
    /// </summary>
    /// <param name="reportPath">The path to the DMARC report file.</param>
    /// <param name="message">The email containing the report, if available.</param>
    /// <returns>The result of the report import.</returns>
    public ImportResult Import(string reportPath, MimeMessage? message = null)
    {
        if (!System.IO.File.Exists(reportPath))
        {
            Log.Warning("DMARC report file not found: {FileName}", reportPath); 
            return ImportResult.Failed;
        }

        string? temporaryFile = null;

        try
        {
            DecompressReportContext context = new();
            
            switch (Path.GetExtension(reportPath).ToLowerInvariant())
            {
                case ".xml":
                    return ImportXml(reportPath, reportPath, message);
                case ".gz":
                    context.SetStrategy(new DecompressReportGZIP());
                    break;
                case ".zip":
                    context.SetStrategy(new DecompressReportZIP());
                    break;
                default:
                    Log.Warning("Unsupported DMARC report file extension: {FileName}", reportPath);
                    return ImportResult.Failed;
            }

            temporaryFile = context.Decompress(reportPath);
            
            if (string.IsNullOrWhiteSpace(temporaryFile) || !System.IO.File.Exists(temporaryFile))
            {
                Log.Warning("DMARC report could not be decompressed: {FileName}", reportPath);
                return ImportResult.Failed;
            }

            return ImportXml(reportPath, temporaryFile, message);
        }
        catch (InvalidDataException ex)
        {
            Log.Warning(ex, "Invalid DMARC report archive: {FileName}", reportPath);
        }
        catch (IOException ex)
        {
            Log.Error(ex, "DMARC report could not be decompressed: {FileName}", reportPath);
        }
        catch (UnauthorizedAccessException ex)
        {
            Log.Error(ex, "Access to the DMARC report was denied: {FileName}", reportPath);
        }
        finally
        {
            if (!string.IsNullOrWhiteSpace(temporaryFile))
            {
                try {
                    System.IO.File.Delete(temporaryFile);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    Log.Warning(ex, "Temporary XML file could not be deleted: {FileName}", temporaryFile);
                }
            }
        }

        return ImportResult.Failed;
    }

    /// <summary>
    /// Reads a DMARC aggregate report from an XML file and stores it in the database.
    /// </summary>
    /// <param name="reportPath">The original report file path.</param>
    /// <param name="xmlPath">The path to the XML document.</param>
    /// <param name="message">The email containing the report, if available.</param>
    /// <returns>The result of the report import.</returns>
    private ImportResult ImportXml(string reportPath, string xmlPath, MimeMessage? message = null)
    {
        try
        {
            FileName? fileName = FileName.Create(reportPath);
            
            if (fileName is null)
            {
                Log.Warning("Invalid DMARC report filename: {FileName}", reportPath);
                return ImportResult.Failed;
            }

            XmlDocument document = new();
            document.Load(xmlPath); 
            
            IFeedback? feedback = FeedbackFactory.Create(document);
            
            if (feedback is null) 
            {
                Log.Warning("DMARC feedback could not be determined: {FileName}", reportPath);
                return ImportResult.Failed;
            }

            IStorage? storage = StorageFactory.Create(feedback, connection);
            
            if (storage is null) {
                Log.Warning("DMARC storage could not be determined: {FileName}", reportPath);
                return ImportResult.Failed;
            }

            Report report = new() { 
                Document = document, 
                Feedback = feedback, 
                FileName = fileName, 
                Message = message 
            };
            
            if (storage.Exists(report))
            { 
                Log.Information("DMARC report already exists: {FileName}", reportPath);
                return ImportResult.Duplicate;
            }

            if (!storage.Save(report)) {
                Log.Warning("DMARC report could not be saved: {FileName}", reportPath);
                return ImportResult.Failed;
            }

            Log.Information("DMARC report successfully imported: {FileName}", reportPath);
            return ImportResult.Imported;
        }
        catch (InvalidDataException ex)
        {
            Log.Warning(ex, "Invalid DMARC report: {FileName}", reportPath);
        }
        catch (XmlException ex)
        {
            Log.Warning(ex, "Invalid XML document: {FileName}", xmlPath);
        }
        catch (InvalidOperationException ex)
        {
            Log.Error(ex, "DMARC report processing failed: {FileName}", reportPath);
        }
        catch (IOException ex)
        {
            Log.Error(ex, "DMARC report could not be read: {FileName}", xmlPath);
        }
        catch (UnauthorizedAccessException ex)
        {
            Log.Error(ex, "Access to the DMARC report was denied: {FileName}", xmlPath);
        }
        catch (DbException ex)
        {
            Log.Error(ex, "Database error while importing DMARC report: {FileName}", reportPath);
        }

        return ImportResult.Failed;
    }
}
