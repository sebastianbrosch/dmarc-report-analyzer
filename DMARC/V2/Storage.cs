using MimeKit;
using System.Data;
using System.Xml;

namespace DMARCReportAnalyzer.DMARC.V2;

/// <summary>
/// Provides database storage for DMARC 2.0 aggregate reports.
/// </summary>
/// <param name="connection">The database connection used to store and retrieve reports.</param>
public class Storage(IDbConnection connection) : DMARC.Storage(connection)
{
    /// <summary>
    /// Stores the SPF and DKIM authentication results of a DMARC record.
    /// </summary>
    /// <param name="recordId">The database identifier of the associated DMARC record.</param>
    /// <param name="authResults">The authentication results to store.</param>
    /// <returns>True if the authentication results were stored successfully; otherwise, false.</returns>
    private bool SaveAuthResults(long recordId, Schema.AuthResultType? authResults)
    {
        if (authResults is null)
        {
            return false;
        }

        for (int sequenceNumber = 0; sequenceNumber < authResults.SPF.Count; sequenceNumber++)
        {
            Schema.SPFAuthResultType spfAuthResult = authResults.SPF[sequenceNumber];

            Database.CreateAuthResultSPF(new DMARCReportAnalyzer.Database.DTO.AuthResultSPF(
                recordId,
                sequenceNumber,
                spfAuthResult.Domain ?? string.Empty,
                TryGetEnumStringValue(spfAuthResult.Scope),
                GetEnumStringValue(spfAuthResult.Result),
                spfAuthResult.HumanResult?.Value,
                spfAuthResult.HumanResult?.Language
            ));
        }

        for (int sequenceNumber = 0; sequenceNumber < authResults.DKIM.Count; sequenceNumber++)
        {
            Schema.DKIMAuthResultType dkimAuthResult = authResults.DKIM[sequenceNumber];

            Database.CreateAuthResultDKIM(new DMARCReportAnalyzer.Database.DTO.AuthResultDKIM(
                recordId,
                sequenceNumber,
                dkimAuthResult.Domain ?? string.Empty,
                dkimAuthResult.Selector,
                GetEnumStringValue(dkimAuthResult.Result),
                dkimAuthResult.HumanResult?.Value,
                dkimAuthResult.HumanResult?.Language
            ));
        }

        return true;
    }

    /// <summary>
    /// Stores the XML document, version information and optional email details of a DMARC report.
    /// </summary>
    /// <param name="feedback">The deserialized DMARC report.</param>
    /// <param name="documentXml">The XML document containing the report.</param>
    /// <param name="message">The email containing the report, if available.</param>
    /// <returns>The database-generated report identifier, or null if the feedback or XML document is missing.</returns>
    private long? SaveFeedback(Schema.Feedback feedback, XmlDocument documentXml, MimeMessage? message)
    {
        if (feedback is null || documentXml is null)
        {
            return null;
        }

        return Database.CreateFeedback(new DMARCReportAnalyzer.Database.DTO.Feedback(
            0,
            documentXml.InnerXml,
            DateTime.UtcNow,
            message?.From.Mailboxes.FirstOrDefault()?.Address,
            message?.Date.UtcDateTime,
            message?.MessageId,
            feedback.Version?.ToString(System.Globalization.CultureInfo.InvariantCulture),
            2
        ));
    }

    /// <summary>
    /// Stores the information extracted from the DMARC report filename.
    /// </summary>
    /// <param name="feedbackId">The database identifier of the associated report.</param>
    /// <param name="fileName">The parsed filename information.</param>
    /// <returns>True if the filename information was stored successfully; otherwise, false.</returns>
    private bool SaveFileName(long feedbackId, FileName fileName)
    {
        if (fileName is null)
        {
            return false;
        }

        Database.CreateFileName(new DMARCReportAnalyzer.Database.DTO.FileName(
            feedbackId,
            fileName.Receiver,
            fileName.Domain,
            fileName.Begin,
            fileName.End,
            fileName.UniqueId,
            fileName.ToString()
        ));

        return true;
    }

    /// <summary>
    /// Stores the report metadata and an optional error message.
    /// </summary>
    /// <param name="feedbackId">The database identifier of the associated report.</param>
    /// <param name="metadata">The report metadata to store.</param>
    /// <returns>True if the metadata and any associated error message were stored successfully; otherwise, false.</returns>
    private bool SaveMetadata(long feedbackId, Schema.ReportMetadataType? metadata)
    {
        if (metadata is null)
        {
            return false;
        }

        Database.CreateMetadata(new DMARCReportAnalyzer.Database.DTO.Metadata(
            feedbackId,
            metadata.ReportId ?? string.Empty,
            metadata.Organization ?? string.Empty,
            metadata.Email ?? string.Empty,
            metadata.ExtraContactInfo?.Value,
            metadata.ExtraContactInfo?.Language,
            metadata.DateRange?.Begin ?? DateTime.MinValue,
            metadata.DateRange?.End ?? DateTime.MaxValue,
            metadata.Generator
        ));

        if (metadata.Error is not null) 
        {
            Database.CreateMetadataError(new DMARCReportAnalyzer.Database.DTO.MetadataError(
                feedbackId, 
                0, 
                metadata.Error.Value ?? string.Empty, 
                metadata.Error.Language
            ));
        }

        return true;
    }

    /// <summary>
    /// Stores the evaluated DMARC policy and associated policy override reasons.
    /// </summary>
    /// <param name="recordId">The database identifier of the associated DMARC record.</param>
    /// <param name="policyEvaluated">The evaluated policy to store.</param>
    /// <returns>True if the evaluated policy and override reasons were stored successfully; otherwise, false.</returns>
    private bool SavePolicyEvaluated(long recordId, Schema.PolicyEvaluatedType? policyEvaluated)
    {
        if (policyEvaluated is null)
        {
            return false;
        }

        Database.CreatePolicyEvaluated(new DMARCReportAnalyzer.Database.DTO.PolicyEvaluated(
            recordId,
            GetEnumStringValue(policyEvaluated.Disposition),
            GetEnumStringValue(policyEvaluated.DKIM),
            GetEnumStringValue(policyEvaluated.SPF)
        ));

        for (int sequenceNumber = 0; sequenceNumber < policyEvaluated.Reasons.Count; sequenceNumber++)
        {
            Schema.PolicyOverrideReason reason = policyEvaluated.Reasons[sequenceNumber];

            Database.CreatePolicyEvaluatedReason(new DMARCReportAnalyzer.Database.DTO.PolicyEvaluatedReason(
                recordId,
                sequenceNumber,
                GetEnumStringValue(reason.Type),
                reason.Comment?.Value,
                reason.Comment?.Language
            ));
        }

        return true;
    }

    /// <summary>
    /// Stores the DMARC policy published by the domain owner.
    /// </summary>
    /// <param name="feedbackId">The database identifier of the associated report.</param>
    /// <param name="policyPublished">The published policy to store.</param>
    /// <returns>True if the published policy was stored successfully; otherwise, false.</returns>
    private bool SavePolicyPublished(long feedbackId, Schema.PolicyPublishedType? policyPublished)
    {
        if (policyPublished is null)
        {
            return false;
        }

        Database.CreatePolicyPublished(new DMARCReportAnalyzer.Database.DTO.PolicyPublished(
            feedbackId,
            policyPublished.Domain ?? string.Empty,
            TryGetEnumStringValue(policyPublished.AlignmentDKIM),
            TryGetEnumStringValue(policyPublished.AlignmentSPF),
            GetEnumStringValue(policyPublished.Policy),
            TryGetEnumStringValue(policyPublished.SubPolicy),
            TryGetEnumStringValue(policyPublished.NonExistentSubPolicy),
            null,
            TryGetEnumStringValue(policyPublished.DiscoveryMethod),
            policyPublished.FailureOptions,
            TryGetEnumStringValue(policyPublished.Testing)
        ));

        return true;
    }

    /// <summary>
    /// Stores all DMARC records, including their evaluated policies and authentication results.
    /// </summary>
    /// <param name="feedbackId">The database identifier of the associated report.</param>
    /// <param name="records">The DMARC records to store.</param>
    /// <returns>True if all records were stored successfully; otherwise, false.</returns>
    private bool SaveRecords(long feedbackId, List<Schema.RecordType> records)
    {
        if (records.Count == 0)
        {
            return false;
        }

        foreach (Schema.RecordType record in records)
        {
            if (record.Row is null || record.Identifiers is null || string.IsNullOrWhiteSpace(record.Identifiers.HeaderFrom))
            {
                return false;
            }

            long recordId = Database.CreateRecord(new DMARCReportAnalyzer.Database.DTO.Record(
                0,
                feedbackId,
                record.Row.SourceIP ?? string.Empty,
                record.Row.Count ?? 0,
                record.Identifiers.EnvelopeTo,
                record.Identifiers.EnvelopeFrom,
                record.Identifiers.HeaderFrom
            ));

            if (!SavePolicyEvaluated(recordId, record.Row.PolicyEvaluated))
            {
                return false;
            }

            if (!SaveAuthResults(recordId, record.AuthResults))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Checks whether a DMARC report with the same report identifier, reporting organization,
    /// policy domain and reporting period already exists in the database.
    /// </summary>
    /// <param name="report">The DMARC report to check.</param>
    /// <returns>True if a matching report exists; otherwise, false.</returns>
    /// <exception cref="InvalidDataException">The report contains insufficient information for duplicate detection.</exception>
    public override bool Exists(Report report)
    {
        Schema.Feedback feedback = (Schema.Feedback)report.Feedback;
        Schema.ReportMetadataType? metadata = feedback.ReportMetadata;
        Schema.PolicyPublishedType? policyPublished = feedback.PolicyPublished;
        
        if (metadata is null || metadata.DateRange is null || policyPublished is null || string.IsNullOrWhiteSpace(metadata.ReportId) || string.IsNullOrWhiteSpace(metadata.Organization) || string.IsNullOrWhiteSpace(policyPublished.Domain))
        {
            throw new InvalidDataException("The DMARC report does not contain all information required for duplicate detection.");
        }
        
        return Database.ReportExists(metadata.ReportId, metadata.Organization, policyPublished.Domain, metadata.DateRange.Begin, metadata.DateRange.End);
    }

    /// <summary>
    /// Saves a complete DMARC report and its associated information in a single database transaction.
    /// </summary>
    /// <param name="report">The DMARC report to save.</param>
    /// <returns>True if the report was saved successfully; otherwise, false.</returns>
    public override bool Save(Report report)
    {
        Schema.Feedback feedback = (Schema.Feedback)report.Feedback;

        using IDbTransaction transaction = Connection.BeginTransaction();

        long? feedbackId = SaveFeedback(feedback, report.Document, report.Message);

        if (feedbackId is null)
        {
            transaction.Rollback();
            return false;
        }

        if (!SaveFileName(feedbackId.Value, report.FileName) || 
            !SaveMetadata(feedbackId.Value, feedback.ReportMetadata) ||
            !SavePolicyPublished(feedbackId.Value, feedback.PolicyPublished) ||
            !SaveRecords(feedbackId.Value, feedback.Records))
        {
            transaction.Rollback();
            return false;
        }

        transaction.Commit();
        return true;
    }
}
