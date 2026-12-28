using Dapper;
using DMARCReportAnalyzer.Decompression;
using DMARCReportAnalyzer.DMARC;
using ScottPlot;
using ScottPlot.WinForms;
using Serilog;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.Diagnostics;
using System.Xml;

namespace DMARCReportAnalyzer;

public partial class FormMain : Form
{
    /// <summary>
    /// The database connection to the currently open database.
    /// </summary>
    private DbConnection? Connection;



    private bool IsInitialization = false;

    public FormMain()
    {
        InitializeComponent();
        tsslblReportCount.Visible = false;
        tsslblDatabaseName.Visible = false;
        tsslblDomainCount.Visible = false;
        tsslblDatabaseName.Text = string.Empty;
        tsslblReportCount.Text = string.Empty;
        tsslblDomainCount.Text = string.Empty;
    }

    struct MessageOverTime
    {
        public DateTime report_date;
        public int message_count;
    }

    struct ReportsTimeSpan
    {
        public DateTime? report_begin;
        public DateTime? report_end;
    }

    struct DKIMSPF
    {
        public DateTime report_date;
        public int dkim_pass_count;
        public int dkim_fail_count;
        public int spf_pass_count;
        public int spf_fail_count;
    }

    private bool SetConnection(string path, bool create)
    {
        if (!create && !File.Exists(path))
        {
            return false;
        }

        SQLiteConnectionStringBuilder builder = new();
        builder.DataSource = path;
        builder.Version = 3;
        builder.FailIfMissing = !create;

        Connection = new SQLiteConnection(builder.ConnectionString);
        Connection.Open();

        Connection.Execute("PRAGMA foreign_keys = ON;");

        return true;
    }

    private void OpenDatabaseToolStripMenuItem_Click(object sender, EventArgs e)
    {
        using (OpenFileDialog dlgOpenDatabase = new OpenFileDialog())
        {
            dlgOpenDatabase.DefaultExt = "*.sqlite";
            dlgOpenDatabase.Filter = "SQLite Datenbank|*.sqlite;*.sqlite3;*.db;*.db3;*.s3db;*.sl3";
            dlgOpenDatabase.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            dlgOpenDatabase.Multiselect = false;
            dlgOpenDatabase.ReadOnlyChecked = false;
            dlgOpenDatabase.SelectReadOnly = false;
            dlgOpenDatabase.ShowHelp = false;
            dlgOpenDatabase.ShowHiddenFiles = false;
            dlgOpenDatabase.ShowPinnedPlaces = true;
            dlgOpenDatabase.ShowPreview = false;
            dlgOpenDatabase.ShowReadOnly = false;
            dlgOpenDatabase.SupportMultiDottedExtensions = false;
            dlgOpenDatabase.Title = "Datenbank auswählen";

            if (dlgOpenDatabase.ShowDialog() == DialogResult.OK && File.Exists(dlgOpenDatabase.FileName))
            {
                //using FormPassword frmPassword = new FormPassword("Password for existing database");

                //if (frmPassword.ShowDialog(this) != DialogResult.OK)
                //{
                //    MessageBox.Show(this, "The password prompt was canceled by the user.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    return;
                //}

                SetConnection(dlgOpenDatabase.FileName, false);
            }
        }

        LoadDatabase();
    }

    private void NewDatabaseToolStripMenuItem_Click(object sender, EventArgs e)
    {
        using (SaveFileDialog dlgNewDatabase = new SaveFileDialog())
        {
            dlgNewDatabase.CheckWriteAccess = true;
            dlgNewDatabase.DefaultExt = "*.sqlite";
            dlgNewDatabase.DereferenceLinks = true;
            dlgNewDatabase.Filter = "SQLite Datenbank|*.sqlite;*.sqlite3;*.db;*.db3;*.s3db;*.sl3";
            dlgNewDatabase.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            dlgNewDatabase.OverwritePrompt = true;
            dlgNewDatabase.RestoreDirectory = true;
            dlgNewDatabase.ShowHelp = false;
            dlgNewDatabase.ShowHiddenFiles = false;
            dlgNewDatabase.ShowPinnedPlaces = true;
            dlgNewDatabase.SupportMultiDottedExtensions = false;
            dlgNewDatabase.Title = "Datenbank erstellen";

            if (dlgNewDatabase.ShowDialog() == DialogResult.OK)
            {
                if (File.Exists(dlgNewDatabase.FileName))
                {
                    MessageBox.Show("The database " + Path.GetFileName(dlgNewDatabase.FileName) + " already exists.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //using FormPassword frmPassword = new FormPassword("Password for new database");

                //if (frmPassword.ShowDialog(this) != DialogResult.OK)
                //{
                //    MessageBox.Show(this, "The password prompt was canceled by the user.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    return;
                //}

                if (SetConnection(dlgNewDatabase.FileName, true))
                {
                    if (this.Connection is not null)
                    {
                        DMARCReportAnalyzer.Database.Database database = new DMARCReportAnalyzer.Database.Database(Connection);

                        if (!database.InitializeDatabase())
                        {
                            MessageBox.Show(this, "The database couldn't be initialized.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }
                else
                {
                    MessageBox.Show(this, "The connection to the selected database could not be established.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        LoadDatabase();
    }

    private void LoadDatabase()
    {
        if (Connection is null)
        {
            return;
        }

        int reportCount = Connection.ExecuteScalar<int>("SELECT COUNT(id) FROM feedback");
        tsslblReportCount.Text = reportCount + ((reportCount == 1) ? " Report" : " Reports");
        int domainCount = Connection.ExecuteScalar<int>("SELECT COUNT(DISTINCT domain) FROM policy_published");
        tsslblDomainCount.Text = domainCount + ((domainCount == 1) ? " Domain" : " Domains");

        StatusStripMain.ShowItemToolTips = true;
        string databaseFilePath = ((SQLiteConnection)Connection).FileName;
        tsslblDatabaseName.Text = Path.GetFileName(databaseFilePath);
        tsslblDatabaseName.ToolTipText = databaseFilePath;

        tsslblReportCount.Visible = true;
        tsslblDatabaseName.Visible = true;
        tsslblDomainCount.Visible = true;

        ReportsTimeSpan dateRange = Connection.QuerySingle<ReportsTimeSpan>("SELECT DATE(MIN(report_begin)) report_begin, DATE(MAX(report_end)) report_end FROM metadata");

        if (dateRange.report_begin is null || dateRange.report_end is null)
        {
            return;
        }

        DateTime begin = dateRange.report_end.Value.AddDays(-7);
        IsInitialization = true;
        DateTimePickerStart.Value = begin;
        DateTimePickerEnd.Value = dateRange.report_end.Value;
        IsInitialization = false;

        LoadSenderOverview(DateTimePickerStart.Value, DateTimePickerEnd.Value);
        LoadReportOverview(DateTimePickerStart.Value, DateTimePickerEnd.Value);
        LoadPlotMessagesOverTime(DateTimePickerStart.Value, DateTimePickerEnd.Value);
    }

    private void LoadReportOverview(DateTime? begin, DateTime? end)
    {
        if (Connection is null)
        {
            return;
        }

        IDataReader reader;

        string beginSQL = FormatDateForSQL(begin);
        string endSQL = FormatDateForSQL(end);

        if (string.IsNullOrWhiteSpace(beginSQL) || string.IsNullOrWhiteSpace(endSQL))
        {
            reader = Connection.ExecuteReader("SELECT m.organization, SUM(count) AS message_count FROM record r INNER JOIN metadata m ON r.feedback_id = m.feedback_id INNER JOIN metadata_expansion me ON r.feedback_id = me.feedback_id GROUP BY m.organization");
        }
        else
        {
            reader = Connection.ExecuteReader("SELECT m.organization, SUM(count) AS message_count FROM record r INNER JOIN metadata m ON r.feedback_id = m.feedback_id INNER JOIN metadata_expansion me ON r.feedback_id = me.feedback_id WHERE me.report_date BETWEEN @begin AND @end GROUP BY m.organization", new { begin = beginSQL, end = endSQL });
        }

        DataSet dsReporterOverview = new DataSet();
        dsReporterOverview.EnforceConstraints = false;
        DataTable dtReporterOverview = dsReporterOverview.Tables.Add("reporter");

        dtReporterOverview.Load(reader);
        dgvReporterOverview.AutoGenerateColumns = false;
        dgvReporterOverview.ReadOnly = true;
        dgvReporterOverview.DataSource = dtReporterOverview;
        dgvReporterOverview.Sort(dgvReporterOverview_MessageCount, System.ComponentModel.ListSortDirection.Descending);
        dgvReporterOverview.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgvReporterOverview.ColumnHeadersDefaultCellStyle.BackColor;
    }

    private void LoadSenderOverview(DateTime? begin, DateTime? end)
    {
        if (Connection is null)
        {
            return;
        }

        IDataReader reader;

        string beginSQL = FormatDateForSQL(begin);
        string endSQL = FormatDateForSQL(end);

        if (string.IsNullOrWhiteSpace(beginSQL) || string.IsNullOrWhiteSpace(endSQL))
        {
            reader = Connection.ExecuteReader("SELECT source_ip, SUM(r.count) message_count FROM record r GROUP BY source_ip");
        }
        else
        {
            reader = Connection.ExecuteReader("SELECT source_ip, SUM(r.count) message_count FROM record r INNER JOIN metadata_expansion me ON r.feedback_id = me.feedback_id WHERE me.report_date BETWEEN @begin AND @end GROUP BY source_ip", new { begin = beginSQL, end = endSQL });
        }

        DataSet dsSenderOverview = new DataSet();
        dsSenderOverview.EnforceConstraints = false;
        DataTable dtSenderOverview = dsSenderOverview.Tables.Add("senders");

        dtSenderOverview.Load(reader);
        dgvSenderOverview.AutoGenerateColumns = false;
        dgvSenderOverview.ReadOnly = true;
        dgvSenderOverview.DataSource = dtSenderOverview;
        dgvSenderOverview.Sort(dgvSenderOverview_MessageCount, System.ComponentModel.ListSortDirection.Descending);
        dgvSenderOverview.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgvSenderOverview.ColumnHeadersDefaultCellStyle.BackColor;
    }

    private string FormatDateForSQL(DateTime? value)
    {
        if (value is not null && value.HasValue)
        {
            return value.Value.Date.ToString("yyyy-MM-dd");
        }
        else
        {
            return string.Empty;
        }
    }

    private void LoadPlotMessagesOverTime(DateTime? begin, DateTime? end)
    {
        if (Connection is null)
        {
            return;
        }

        string sqlMessagesOverTime = string.Empty;
        IEnumerable<MessageOverTime>? messages;

        string beginSQL = FormatDateForSQL(begin);
        string endSQL = FormatDateForSQL(end);

        if (string.IsNullOrWhiteSpace(beginSQL) || string.IsNullOrWhiteSpace(endSQL))
        {
            return;
        }

        sqlMessagesOverTime = @"
            SELECT report_date, SUM(r.count) message_count
            FROM metadata m 
            INNER JOIN metadata_expansion me ON me.feedback_id = m.feedback_id 
            INNER JOIN record r ON m.feedback_id = r.feedback_id
            WHERE report_date BETWEEN @begin AND @end
            GROUP BY report_date
            ORDER BY report_date ASC";
        messages = Connection.Query<MessageOverTime>(sqlMessagesOverTime, new { begin = beginSQL, end = endSQL });

        DateTime[] dataX = messages!.ToList<MessageOverTime>().Select(x => x.report_date).ToArray<DateTime>();
        int[] dataY = messages!.ToList<MessageOverTime>().Select(x => x.message_count).ToArray<int>();

        double[] xs = dataX.Select(d => d.ToOADate()).ToArray();
        double[] ys = dataY.Select(v => (double)v).ToArray();

        plotMessagesOverTime.Plot.Clear();
        plotMessagesOverTime.Plot.Add.Bars(xs, ys);
        plotMessagesOverTime.Plot.Axes.Margins(bottom: 0);

        var dtAx = plotMessagesOverTime.Plot.Axes.DateTimeTicksBottom();

        dtAx.TickGenerator = new ScottPlot.TickGenerators.DateTimeFixedInterval(
            new ScottPlot.TickGenerators.TimeUnits.Day(), 1,
            new ScottPlot.TickGenerators.TimeUnits.Day(), 1,
            dt => new DateTime(dt.Year, dt.Month, dt.Day)
        );

        plotMessagesOverTime.Plot.Axes.SetLimitsX(begin!.Value.AddHours(-12).ToOADate(), end!.Value.AddHours(12).ToOADate());

        plotMessagesOverTime.Plot.Axes.Bottom.TickLabelStyle.Rotation = 90;
        plotMessagesOverTime.Plot.Axes.Bottom.TickLabelStyle.Alignment = Alignment.MiddleLeft;
        plotMessagesOverTime.Plot.Axes.Bottom.MinimumSize = 70;

        plotMessagesOverTime.Refresh();

        string sqlDKIMSPF = @"
            SELECT me.report_date,
            SUM(CASE WHEN pe.dkim = 'pass' THEN r.count ELSE 0 END) dkim_pass_count, 
            SUM(CASE WHEN pe.dkim = 'fail' THEN r.count ELSE 0 END) dkim_fail_count,
            SUM(CASE WHEN pe.spf = 'pass' THEN r.count ELSE 0 END) spf_pass_count,
            SUM(CASE WHEN pe.spf = 'fail' THEN r.count ELSE 0 END) spf_fail_count
            FROM policy_evaluated pe 
            INNER JOIN record r ON pe.record_id = r.id 
            INNER JOIN metadata_expansion me ON r.feedback_id = me.feedback_id 
            WHERE report_date BETWEEN @begin AND @end
            GROUP BY me.report_date
            ORDER BY me.report_date ASC";
        IEnumerable<DKIMSPF> datas = Connection.Query<DKIMSPF>(sqlDKIMSPF, new { begin = beginSQL, end = endSQL });

        LoadPlotDKIM(datas, PlotDKIM, begin, end);
        LoadPlotSPF(datas, PlotSPF, begin, end);
    }

    private void LoadPlotDKIM(IEnumerable<DKIMSPF> datas, FormsPlot plot, DateTime? begin, DateTime? end)
    {
        ScottPlot.Palettes.Category10 palette = new();
        List<Bar> bars = new();

        int sum_pass = 0;
        int sum_fail = 0;

        foreach (DKIMSPF data in datas)
        {
            sum_pass += data.dkim_pass_count;
            sum_fail += data.dkim_fail_count;

            bars.Add(new() { Position = data.report_date.ToOADate(), ValueBase = 0, Value = data.dkim_pass_count, FillColor = palette.GetColor(0) });
            bars.Add(new() { Position = data.report_date.ToOADate(), ValueBase = data.dkim_pass_count, Value = data.dkim_fail_count + data.dkim_pass_count, FillColor = palette.GetColor(1) });
        }

        decimal pass_percentage = 0;
        decimal fail_percentage = 0;

        if (sum_pass > 0 || sum_fail > 0)
        {
            pass_percentage = (decimal)sum_pass / (sum_pass + sum_fail) * 100;
            fail_percentage = 100 - pass_percentage;
        }

        lblDKIM_Information.Text = string.Format("Pass: {0:0.##}% ({1}) - Fail: {2:0.##}% ({3})", pass_percentage, sum_pass, fail_percentage, sum_fail);

        plot.Plot.Clear();
        plot.Plot.Add.Bars(bars);
        plot.Plot.Axes.Margins(bottom: 0);

        var dtAxx = plot.Plot.Axes.DateTimeTicksBottom();

        dtAxx.TickGenerator = new ScottPlot.TickGenerators.DateTimeFixedInterval(
            new ScottPlot.TickGenerators.TimeUnits.Day(), 1,
            new ScottPlot.TickGenerators.TimeUnits.Day(), 1,
            dt => new DateTime(dt.Year, dt.Month, dt.Day));

        plot.Plot.Axes.Bottom.TickLabelStyle.Rotation = 90;
        plot.Plot.Axes.Bottom.TickLabelStyle.Alignment = Alignment.MiddleLeft;
        plot.Plot.Axes.Bottom.MinimumSize = 70;

        plot.Plot.Axes.SetLimitsX(begin!.Value.AddHours(-12).ToOADate(), end!.Value.AddHours(12).ToOADate());

        plot.Plot.Legend.IsVisible = true;
        plot.Plot.Legend.Alignment = Alignment.UpperLeft;
        plot.Plot.Legend.ManualItems.Clear();
        plot.Plot.Legend.ManualItems.Add(new() { LabelText = "DKIM Pass", FillColor = palette.GetColor(0) });
        plot.Plot.Legend.ManualItems.Add(new() { LabelText = "DKIM Fail", FillColor = palette.GetColor(1) });

        plot.Refresh();
    }

    private void LoadPlotSPF(IEnumerable<DKIMSPF> datas, FormsPlot plot, DateTime? begin, DateTime? end)
    {
        ScottPlot.Palettes.Category10 palette = new();
        List<Bar> bars = new();

        int sum_pass = 0;
        int sum_fail = 0;

        foreach (DKIMSPF data in datas)
        {
            sum_pass += data.spf_pass_count;
            sum_fail += data.spf_fail_count;

            bars.Add(new() { Position = data.report_date.ToOADate(), ValueBase = 0, Value = data.spf_pass_count, FillColor = palette.GetColor(0) });
            bars.Add(new() { Position = data.report_date.ToOADate(), ValueBase = data.spf_pass_count, Value = data.spf_fail_count + data.spf_pass_count, FillColor = palette.GetColor(1) });
        }

        decimal pass_percentage = 0;
        decimal fail_percentage = 0;

        if (sum_pass > 0 || sum_fail > 0)
        {
            pass_percentage = (decimal)sum_pass / (sum_pass + sum_fail) * 100;
            fail_percentage = 100 - pass_percentage;
        }

        lblSPF_Information.Text = string.Format("Pass: {0:0.##} ({1}) - Fail: {2:0.##} ({3})", pass_percentage, sum_pass, fail_percentage, sum_fail);

        plot.Plot.Clear();
        plot.Plot.Add.Bars(bars);
        plot.Plot.Axes.Margins(bottom: 0);

        var dtAxx = plot.Plot.Axes.DateTimeTicksBottom();

        dtAxx.TickGenerator = new ScottPlot.TickGenerators.DateTimeFixedInterval(
            new ScottPlot.TickGenerators.TimeUnits.Day(), 1,
            new ScottPlot.TickGenerators.TimeUnits.Day(), 1,
            dt => new DateTime(dt.Year, dt.Month, dt.Day));

        plot.Plot.Axes.Bottom.TickLabelStyle.Rotation = 90;
        plot.Plot.Axes.Bottom.TickLabelStyle.Alignment = Alignment.MiddleLeft;
        plot.Plot.Axes.Bottom.MinimumSize = 70;

        plot.Plot.Axes.SetLimitsX(begin!.Value.AddHours(-12).ToOADate(), end!.Value.AddHours(12).ToOADate());

        plot.Plot.Legend.IsVisible = true;
        plot.Plot.Legend.Alignment = Alignment.UpperLeft;
        plot.Plot.Legend.ManualItems.Clear();
        plot.Plot.Legend.ManualItems.Add(new() { LabelText = "SPF Pass", FillColor = palette.GetColor(0) });
        plot.Plot.Legend.ManualItems.Add(new() { LabelText = "SPF Fail", FillColor = palette.GetColor(1) });

        plot.Refresh();
    }

    private void DateTimePickerStart_ValueChanged(object sender, EventArgs e)
    {
        if (Connection is null || IsInitialization)
        {
            return;
        }

        LoadSenderOverview(DateTimePickerStart.Value, DateTimePickerEnd.Value);
        LoadReportOverview(DateTimePickerStart.Value, DateTimePickerEnd.Value);
        LoadPlotMessagesOverTime(DateTimePickerStart.Value, DateTimePickerEnd.Value);
    }

    private void DateTimePickerEnd_ValueChanged(object sender, EventArgs e)
    {
        if (Connection is null || IsInitialization)
        {
            return;
        }

        LoadSenderOverview(DateTimePickerStart.Value, DateTimePickerEnd.Value);
        LoadReportOverview(DateTimePickerStart.Value, DateTimePickerEnd.Value);
        LoadPlotMessagesOverTime(DateTimePickerStart.Value, DateTimePickerEnd.Value);
    }

    private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (Connection is null)
        {
            MessageBox.Show(this, "Please open a database first.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using (FormReports frmReports = new FormReports(Connection))
        {
            frmReports.StartPosition = FormStartPosition.CenterParent;
            frmReports.ShowDialog(this);
            LoadDatabase();
        }
    }

    private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
    {
        Connection?.Close();
    }

    private void mnuItemLogs_Click(object sender, EventArgs e)
    {
        string logsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DMARC Report Analyzer");

        if (System.IO.Directory.Exists(logsFolder))
        {
            Process.Start("explorer.exe", logsFolder);
        }
    }

    private void tsslblDatabaseName_Click(object sender, EventArgs e)
    {
        if (tsslblDatabaseName.ToolTipText is null)
        {
            return;
        }

        string filePath = tsslblDatabaseName.ToolTipText;

        if (File.Exists(filePath))
        {
            Process.Start("explorer.exe", "/select,\"" + filePath + "\"");
        }
    }

    private void eMailPostfachToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (Connection is null)
        {
            MessageBox.Show(this, "Please open a database first.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using (FormImport frmImport = new FormImport(Connection))
        {
            frmImport.StartPosition = FormStartPosition.CenterParent;
            frmImport.ShowDialog(this);
        }

        LoadDatabase();
    }

    private void dateienToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (Connection is null)
        {
            MessageBox.Show(this, "Please open a database first.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string[] reportFiles = [];

        using (OpenFileDialog dlgOpenFiles = new OpenFileDialog())
        {
            dlgOpenFiles.AddExtension = true;
            dlgOpenFiles.CheckFileExists = true;
            dlgOpenFiles.CheckPathExists = true;
            dlgOpenFiles.DefaultExt = ".xml";
            dlgOpenFiles.DereferenceLinks = true;
            dlgOpenFiles.Filter = "XML-Dokument (.xml)|*.xml|Archiv (.xml.gz, .zip)|*.xml.gz;*.zip";
            dlgOpenFiles.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            dlgOpenFiles.Multiselect = true;
            dlgOpenFiles.ReadOnlyChecked = true;
            dlgOpenFiles.RestoreDirectory = true;
            dlgOpenFiles.ShowHelp = false;
            dlgOpenFiles.ShowHiddenFiles = false;
            dlgOpenFiles.ShowPreview = false;
            dlgOpenFiles.ShowReadOnly = false;
            dlgOpenFiles.SupportMultiDottedExtensions = true;
            dlgOpenFiles.Title = "XML-Dokumente auswählen...";
            
            if (dlgOpenFiles.ShowDialog(this) == DialogResult.OK)
            {
                reportFiles = dlgOpenFiles.FileNames;
            }
        }

        if (reportFiles.Length == 0)
        {
            MessageBox.Show(this, "Es wurden keine XML-Dokumente ausgewählt.", "XML-Dokumente", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        List<string> cleanupFiles = [];
        int cntNewReports = 0;

        foreach (string reportPath in reportFiles)
        {
            bool hasErrors = false;
            DecompressReportContext decompressContext = new();

            switch (Path.GetExtension(reportPath).ToLower())
            {
                case ".gz":
                    decompressContext.SetStrategy(new DecompressReportGZIP());
                    break;
                case ".zip":
                    decompressContext.SetStrategy(new DecompressReportZIP());
                    break;
                default:
                    continue;
            }

            string filePathXml = decompressContext.Decompress(reportPath);
            cleanupFiles.Add(filePathXml);

            using (FileStream fileStreamXml = new(filePathXml, FileMode.Open))
            {
                XmlDocument documentXml = new();
                documentXml.Load(fileStreamXml);
                FileName? fileName = FileName.Create(reportPath);
                IFeedback? feedback = FeedbackFactory.Create(documentXml);

                if (fileName is null)
                {
                    hasErrors = true;
                    continue;
                }

                if (feedback is null)
                {
                    hasErrors = true;
                    continue;
                }

                IStorage? storage = StorageFactory.Create(feedback, Connection);

                if (storage is null)
                {
                    hasErrors = true;
                    continue;
                }

                Report report = new() { Document = documentXml, Message = null, Feedback = feedback, FileName = fileName };

                try
                {
                    if (storage.Exists(report))
                    {
                        continue;
                    }

                    if (storage.Save(report))
                    {
                        cntNewReports++;
                    }
                    else
                    {
                        hasErrors = true;
                        continue;
                    }
                }
                catch (InvalidDataException ex)
                {
                    Log.Warning(ex, "Invalid DMARC report: {FileName}", reportPath);
                    hasErrors = true;
                    continue;
                }
            }

            DeleteFiles(cleanupFiles);
        }

        LoadDatabase();
    }

    /// <summary>
    /// Removes a list of files.
    /// </summary>
    /// <param name="filePaths">A list with file paths to be deleted.</param>
    private void DeleteFiles(List<string> filePaths)
    {
        foreach (string filePath in filePaths)
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}
