using Dapper;
using System.Data;
using System.Reflection;

namespace DMARCReportAnalyzer.Database;

/// <summary>
/// Provides methods for managing the database of the DMARC Report Analyzer.
/// </summary>
/// <remarks>
/// This class requires an existing database connection, which must be managed by the caller.
/// The class does not manage connection state or transactions; callers are responsible for 
/// ensuring the connection is open and for handling transaction boundaries if needed.
/// </remarks>
public class Database
{
    /// <summary>
    /// The database connection used for all SQL operations.
    /// </summary>
    private readonly IDbConnection DbConnection;

    /// <summary>
    /// Initializes a new instance of this class using the specified database connection.
    /// </summary>
    /// <param name="dbConnection">The database connection to be used by the new instance of this class.</param>
    public Database(IDbConnection dbConnection)
    {
        this.DbConnection = dbConnection;
    }

    /// <summary>
    /// Inserts a filename record into the database.
    /// </summary>
    /// <param name="fileName">An object containing the filename data to be inserted.</param>
    public void CreateFileName(DTO.FileName fileName)
    {
        this.DbConnection.Execute("INSERT INTO filename (feedback_id, receiver, domain, report_begin, report_end, unique_id, name) VALUES (@FeedbackId, @Receiver, @Domain, @ReportBegin, @ReportEnd, @UniqueId, @Name)", fileName);
    }

    /// <summary>
    /// Inserts a feedback record into the database.
    /// </summary>
    /// <param name="feedback">An object containing the feedback data to be inserted.</param>
    public long CreateFeedback(DTO.Feedback feedback)
    {
        return this.DbConnection.ExecuteScalar<long>("INSERT INTO feedback (data, created, sender, received, message_id, version, schema_version) VALUES (@Data, @Created, @Sender, @Received, @MessageId, @Version, @SchemaVersion) RETURNING id", feedback);
    }

    /// <summary>
    /// Inserts a metadata record into the database.
    /// </summary>
    /// <param name="metadata">An object containing the metadata data to be inserted.</param>
    public void CreateMetadata(DTO.Metadata metadata)
    {
        this.DbConnection.Execute("INSERT INTO metadata (feedback_id, report_id, organization, email, extra_contact_info, extra_contact_info_lang, report_begin, report_end, generator) VALUES (@FeedbackId, @ReportId, @Organization, @Email, @ExtraContactInfo, @ExtraContactInfoLanguage, @ReportBegin, @ReportEnd, @Generator)", metadata);
    }

    /// <summary>
    /// Stores a metadata error in the database.
    /// </summary>
    /// <param name="metadataError">The metadata error to store.</param>
    public void CreateMetadataError(DTO.MetadataError metadataError)
    {
        this.DbConnection.Execute("INSERT INTO metadata_error (feedback_id, sequence, error, error_lang) VALUES (@FeedbackId, @Sequence, @Error, @ErrorLanguage)", metadataError);
    }

    /// <summary>
    /// Inserts a SPF authentication result record into the database.
    /// </summary>
    /// <param name="authResultSPF">An object containing the authentication result data to be inserted.</param>
    public void CreateAuthResultSPF(DTO.AuthResultSPF authResultSPF)
    {
        this.DbConnection.Execute("INSERT INTO auth_result_spf (record_id, sequence, domain, scope, result, human_result, human_result_lang) VALUES (@RecordId, @Sequence, @Domain, @Scope, @Result, @HumanResult, @HumanResultLanguage)", authResultSPF);
    }

    /// <summary>
    /// Inserts a DKIM authentication result record into the database.
    /// </summary>
    /// <param name="authResultDKIM">An object containing the authentication result data to be inserted.</param>
    public void CreateAuthResultDKIM(DTO.AuthResultDKIM authResultDKIM)
    {
        this.DbConnection.Execute("INSERT INTO auth_result_dkim (record_id, sequence, domain, selector, result, human_result, human_result_lang) VALUES (@RecordId, @Sequence, @Domain, @Selector, @Result, @HumanResult, @HumanResultLanguage)", authResultDKIM);
    }

    /// <summary>
    /// Inserts a policy record (evaluated policy) into the database.
    /// </summary>
    /// <param name="policy">An object containing the policy data to be inserted.</param>
    public void CreatePolicyEvaluated(DTO.PolicyEvaluated policy)
    {
        this.DbConnection.Execute("INSERT INTO policy_evaluated (record_id, disposition, dkim, spf) VALUES (@RecordId, @Disposition, @DKIM, @SPF)", policy);
    }

    /// <summary>
    /// Inserts a policy record (published policy) into the database.
    /// </summary>
    /// <param name="policy">An object containing the policy data to be inserted.</param>
    public void CreatePolicyPublished(DTO.PolicyPublished policy)
    {
        this.DbConnection.Execute("INSERT INTO policy_published (feedback_id, domain, adkim, aspf, p, sp, np, pct, discovery_method, fo, testing) VALUES (@FeedbackId, @Domain, @AlignmentDKIM, @AlignmentSPF, @Policy, @SubPolicy, @NonExistentPolicy, @Percentage, @DiscoveryMethod, @FailureOptions, @Testing)", policy);
    }

    /// <summary>
    /// Inserts a record (from feedback) into the database.
    /// </summary>
    /// <param name="record">An object containing the record data to be inserted.</param>
    public long CreateRecord(DTO.Record record)
    {
        return this.DbConnection.ExecuteScalar<long>("INSERT INTO record (feedback_id, source_ip, count, envelope_to, envelope_from, header_from) VALUES (@FeedbackId, @SourceIp, @Count, @EnvelopeTo, @EnvelopeFrom, @HeaderFrom) RETURNING id", record);
    }

    /// <summary>
    /// Inserts a reason record into the database.
    /// </summary>
    /// <param name="reason">An object containing the reason data to be inserted.</param>
    public void CreatePolicyEvaluatedReason(DTO.PolicyEvaluatedReason reason)
    {
        this.DbConnection.Execute("INSERT INTO policy_evaluated_reason (record_id, sequence, type, comment, comment_lang) VALUES (@RecordId, @Sequence, @Type, @Comment, @CommentLanguage)", reason);
    }

    /// <summary>
    /// Gets the database initialization script (SQL) from ressources.
    /// </summary>
    /// <returns>The database initialization script or empty string if the ressource is not available.</returns>
    private string GetInitDatabaseSQL()
    {
        Assembly assembly = Assembly.GetExecutingAssembly();
        using (Stream? stream = assembly.GetManifestResourceStream("DMARCReportAnalyzer.Resources.init-database.sql"))
        {
            if (stream is null)
            {
                return string.Empty;
            }

            using (StreamReader reader = new StreamReader(stream))
            {
                return reader.ReadToEnd();
            }
        }
    }

    /// <summary>
    /// Initializes the database with all required tables.
    /// </summary>
    public bool InitializeDatabase()
    {
        string sql = this.GetInitDatabaseSQL();

        if (!string.IsNullOrWhiteSpace(sql))
        {
            this.DbConnection.Execute(sql);
            return true;
        } else
        {
            return false;
        }
    }

    public bool ReportExists(string reportId, string organization, string domain, DateTime reportBegin, DateTime reportEnd)
    {
        const string sql = """
            SELECT EXISTS (
                SELECT 1
                FROM metadata m INNER JOIN policy_published p ON p.feedback_id = m.feedback_id
                WHERE m.report_id = @ReportId
                    AND m.organization = @Organization
                    AND p.domain = @Domain COLLATE NOCASE
                    AND m.report_begin = @ReportBegin
                    AND m.report_end = @ReportEnd
            );
        """;
        return this.DbConnection.ExecuteScalar<bool>(sql, new { 
            ReportId = reportId, 
            Organization = organization, 
            Domain = domain, 
            ReportBegin = reportBegin, 
            ReportEnd = reportEnd 
        });
    }
}
