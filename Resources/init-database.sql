CREATE TABLE IF NOT EXISTS feedback (
  id INTEGER NOT NULL,
  created DATETIME NOT NULL,
  data TEXT NOT NULL,
  message_id VARCHAR(255) NULL,
  received DATETIME NULL,
  sender VARCHAR(255) NULL,
  version VARCHAR(10) NULL,
  schema_version INTEGER NOT NULL,
  PRIMARY KEY (id)
);

CREATE TABLE IF NOT EXISTS filename (
  feedback_id INTEGER NOT NULL,
  receiver VARCHAR(255) NOT NULL,
  domain VARCHAR(255) NOT NULL,
  report_begin DATETIME NOT NULL,
  report_end DATETIME NOT NULL,
  unique_id VARCHAR(255) NULL,
  name VARCHAR(255) NOT NULL,
  PRIMARY KEY (feedback_id),
  FOREIGN KEY (feedback_id) REFERENCES feedback(id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS metadata (
  feedback_id INTEGER NOT NULL,
  report_id VARCHAR(255) NOT NULL,
  organization VARCHAR(255) NOT NULL,
  email VARCHAR(255) NOT NULL,
  extra_contact_info TEXT NULL,
  extra_contact_info_lang VARCHAR(70) NULL,
  report_begin DATETIME NOT NULL,
  report_end DATETIME NOT NULL,
  generator VARCHAR(255) NULL,
  PRIMARY KEY (feedback_id),
  FOREIGN KEY (feedback_id) REFERENCES feedback(id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS metadata_error (
  feedback_id INTEGER NOT NULL,
  sequence INTEGER NOT NULL,
  error TEXT NOT NULL,
  error_lang VARCHAR(70) NULL,
  PRIMARY KEY (feedback_id, sequence),
  FOREIGN KEY (feedback_id) REFERENCES metadata(feedback_id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS policy_published (
  feedback_id INTEGER NOT NULL,
  domain VARCHAR(255) NOT NULL,
  adkim VARCHAR(1) NULL,
  aspf VARCHAR(1) NULL,
  p VARCHAR(10) NULL,
  sp VARCHAR(10) NULL,
  np VARCHAR(10) NULL,
  pct INTEGER NULL,
  discovery_method VARCHAR(8) NULL,
  fo VARCHAR(255) NULL,
  testing VARCHAR(1) NULL,
  PRIMARY KEY (feedback_id),
  FOREIGN KEY (feedback_id) REFERENCES feedback(id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS record (
  id INTEGER NOT NULL,
  feedback_id INTEGER NOT NULL,
  source_ip VARCHAR(45) NOT NULL,
  count INTEGER NOT NULL,
  envelope_to VARCHAR(255) NULL,
  envelope_from VARCHAR(255) NULL,
  header_from VARCHAR(255) NOT NULL,
  PRIMARY KEY (id),
  FOREIGN KEY (feedback_id) REFERENCES feedback(id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS policy_evaluated (
  record_id INTEGER NOT NULL,
  disposition VARCHAR(10) NULL,
  dkim VARCHAR(4) NULL,
  spf VARCHAR(4) NULL,
  PRIMARY KEY (record_id),
  FOREIGN KEY (record_id) REFERENCES record(id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS policy_evaluated_reason (
  record_id INTEGER NOT NULL,
  sequence INTEGER NOT NULL,
  type VARCHAR(17) NULL,
  comment TEXT NULL,
  comment_lang VARCHAR(70) NULL,
  PRIMARY KEY (record_id, sequence),
  FOREIGN KEY (record_id) REFERENCES policy_evaluated(record_id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS auth_result_dkim (
  record_id INTEGER NOT NULL,
  sequence INTEGER NOT NULL,
  domain VARCHAR(255) NOT NULL,
  selector VARCHAR(255) NULL,
  result VARCHAR(9) NULL,
  human_result TEXT NULL,
  human_result_lang VARCHAR(70) NULL,
  PRIMARY KEY (record_id, sequence),
  FOREIGN KEY (record_id) REFERENCES record(id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS auth_result_spf (
  record_id INTEGER NOT NULL,
  sequence INTEGER NOT NULL,
  domain VARCHAR(255) NOT NULL,
  scope VARCHAR(5) NULL,
  result VARCHAR(9) NULL,
  human_result TEXT NULL,
  human_result_lang VARCHAR(70) NULL,
  PRIMARY KEY (record_id, sequence),
  FOREIGN KEY (record_id) REFERENCES record(id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS mailbox (
  id INTEGER NOT NULL,
  name VARCHAR(60) NOT NULL,
  server VARCHAR(100) NOT NULL,
  port INTEGER NOT NULL,
  username VARCHAR(100) NOT NULL,
  encryption TINYINT NOT NULL,
  source VARCHAR(100) NOT NULL,
  archive VARCHAR(100) NULL,
  mark_as_read BIT NOT NULL DEFAULT 0,
  delete_message BIT NOT NULL DEFAULT 0,
  PRIMARY KEY (id)
);

CREATE VIEW metadata_expansion
AS
SELECT feedback_id,
  CASE
    WHEN DATE(report_begin) = DATE(report_end) THEN
      DATE(report_begin)
    WHEN CAST(strftime('%H', report_begin) AS INTEGER) = 0 AND CAST(strftime('%H', report_end) AS INTEGER) = 0 THEN
      DATE(report_end)
    WHEN CAST(strftime('%H', report_begin) AS INTEGER) >= 19 THEN
      DATE(report_end)
    WHEN CAST(strftime('%H', report_begin) AS INTEGER) < 19 THEN
      DATE(report_begin)
  ELSE
    NULL
  END report_date
FROM metadata;

CREATE INDEX IF NOT EXISTS idx_metadata_report_identity
    ON metadata (report_id, organization, report_begin, report_end);

CREATE INDEX IF NOT EXISTS idx_record_feedback_id 
    ON record (feedback_id);