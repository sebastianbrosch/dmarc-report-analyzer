using Dapper;
using MimeKit;
using System.Data;
using System.Xml;

namespace DMARCReportAnalyzer.DMARC.V2;

/// <summary>
/// Class to store a DMARC report in database.
/// </summary>
/// <param name="connection">A database connection to store a DMARC report.</param>
public class Storage(IDbConnection connection) : DMARC.Storage(connection)
{
    /// <summary>
    /// Saves the Authentication-Results of the DMARC report.
    /// </summary>
    /// <param name="recordId">The ID of the record.</param>
    /// <param name="authResults">The Authentication-Results of the DMARC report.</param>
    /// <returns>Status whether the Authentication-Results were stored successfully to the database.</returns>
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
    /// Saves a DMARC feedback to the database.
    /// </summary>
    /// <param name="feedback">The DMARC feedback to be stored.</param>
    /// <param name="documentXml">The XML document of the DMARC report.</param>
    /// <param name="message">The message with which the DMARC report was sent.</param>
    /// <returns>Status whether the DMARC feedback object was successfully saved to the database.</returns>
    private long? SaveFeedback(Schema.Feedback feedback, XmlDocument documentXml, MimeMessage? message)
    {
        if (feedback is null || documentXml is null)
        {
            return null;
        }

        string? address = message?.From.Mailboxes.FirstOrDefault()?.Address;
        DateTime? received = message?.Date.UtcDateTime;
        string? messageId = message?.MessageId;

        string? version = feedback.Version?.ToString(System.Globalization.CultureInfo.InvariantCulture);

        return Database.CreateFeedback(new DMARCReportAnalyzer.Database.DTO.Feedback(
            0,
            documentXml.InnerXml,
            DateTime.UtcNow,
            address,
            received,
            messageId,
            version,
            2
        ));
    }

    /// <summary>
    /// Saves a DMARC filename to the database.
    /// </summary>
    /// <param name="feedbackId">The ID of the feedback.</param>
    /// <param name="fileName">The filename of the DMARC report.</param>
    /// <returns>Status whether the DMARC filename object was successfully saved to the database.</returns>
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
    /// Saves the metadata of the DMARC report to the database.
    /// </summary>
    /// <param name="feedbackId">The ID of the feedback.</param>
    /// <param name="metadata">The metadata of the DMARC report to be stored.</param>
    /// <returns>Status whether the metadata was successfully saved to the database.</returns>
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
    /// Saves the evaluated policy of the DMARC report to the database.
    /// </summary>
    /// <param name="recordId">The ID of the record.</param>
    /// <param name="policyEvaluated">The evaluated policy of the DMARC report.</param>
    /// <returns>Status whether the evaluated policy was successfully saved to the database.</returns>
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
    /// Saves the published policy of the DMARC report to the database.
    /// </summary>
    /// <param name="feedbackId">The ID of the feedback.</param>
    /// <param name="policyPublished">The published policy of the DMARC report to be stored.</param>
    /// <returns>Status whether the published policy was successfully saved to the database.</returns>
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
    /// Saves a record of the DMARC report to the database.
    /// </summary>
    /// <param name="feedbackId">The ID of the feedback.</param>
    /// <param name="records">A list of all records of the DMARC report.</param>
    /// <returns>Status whether all records of the DMARC report were successfully saved to the database.</returns>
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
    /// Saves a DMARC report in the database.
    /// </summary>
    /// <param name="report">All information from the DMARC report.</param>
    /// <returns>Status indicating whether the DMARC report has been saved.</returns>
    public override bool Save(Report report)
    {
        Schema.Feedback feedback = (Schema.Feedback)report.Feedback;
        XmlDocument documentXml = report.Document;
        MimeKit.MimeMessage? message = report.Message;
        FileName fileName = report.FileName;

        using IDbTransaction transaction = Connection.BeginTransaction();

        long? feedbackId = SaveFeedback(feedback, documentXml, message);

        if (feedbackId == null)
        {
            transaction.Rollback();
            return false;
        }

        if (!SaveFileName(feedbackId.Value, fileName))
        {
            transaction.Rollback();
            return false;
        }

        if (!SaveMetadata(feedbackId.Value, feedback.ReportMetadata))
        {
            transaction.Rollback();
            return false;
        }

        if (!SavePolicyPublished(feedbackId.Value, feedback.PolicyPublished))
        {
            transaction.Rollback();
            return false;
        }

        if (!SaveRecords(feedbackId.Value, feedback.Records))
        {
            transaction.Rollback();
            return false;
        }

        transaction.Commit();
        return true;
    }
}
