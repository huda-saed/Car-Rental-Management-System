using System;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarRentalManagementSystem
{
    /// <summary>
    /// All database work goes through this class, so the forms stay simple.
    /// </summary>
    public static class DatabaseHelper
    {
        // =====================================================================
        //  >>>  CHANGE YOUR SQL SERVER NAME HERE (only this one line)  <<<
        //
        //  SQL Server LocalDB (comes with Visual Studio) :  (localdb)\MSSQLLocalDB
        //  SQL Server Express                            :  .\SQLEXPRESS
        //  Full SQL Server (default instance)            :  .   or   localhost
        //  Remote / named server                         :  MYPC\SQL2022
        // =====================================================================
        public const string ServerName = @"(localdb)\MSSQLLocalDB";

        public const string DatabaseName = "CarRentalMgmtDB";

        // Connection string used by the whole application (Windows Authentication).
        public static string ConnectionString
        {
            get { return BuildConnectionString(DatabaseName); }
        }

        private static string BuildConnectionString(string database)
        {
            return "Server=" + ServerName + ";Database=" + database +
                   ";Trusted_Connection=True;TrustServerCertificate=True;";
        }

        /// <summary>Runs a SELECT and returns the rows as a DataTable (for DataGridView / ComboBox).</summary>
        public static DataTable GetTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                DataTable table = new DataTable();
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }
                return table;
            }
        }

        /// <summary>Runs INSERT / UPDATE / DELETE. Returns the number of rows changed.</summary>
        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Runs a query that returns one value (for example COUNT or SUM).</summary>
        public static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>Creates a SQL parameter (null becomes DBNull).</summary>
        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }


        /// <summary>Runs an INSERT and returns the new identity value (the new row's ID).</summary>
        public static int Insert(string sqlWithoutSelect, params SqlParameter[] parameters)
        {
            object id = Scalar(sqlWithoutSelect + "; SELECT CAST(SCOPE_IDENTITY() AS INT);", parameters);
            return Convert.ToInt32(id);
        }

        /// <summary>Gives a friendly message for common SQL errors (duplicate value, record in use).</summary>
        public static string FriendlySqlMessage(SqlException ex, string duplicateMessage, string inUseMessage)
        {
            if (ex.Number == 2627 || ex.Number == 2601) return duplicateMessage;
            if (ex.Number == 547) return inUseMessage;
            return ex.Message;
        }

        /// <summary>Creates the database, tables and sample data if they do not exist yet.</summary>
        public static void InitializeDatabase()
        {
            string scriptPath = Path.Combine(AppContext.BaseDirectory, "Database", "CarRentalDB.sql");
            if (!File.Exists(scriptPath))
                throw new FileNotFoundException("Database script not found: " + scriptPath);

            string script = File.ReadAllText(scriptPath);
            string[] batches = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

            using (SqlConnection con = new SqlConnection(BuildConnectionString("master")))
            {
                con.Open();
                foreach (string batch in batches)
                {
                    if (string.IsNullOrWhiteSpace(batch)) continue;
                    using (SqlCommand cmd = new SqlCommand(batch, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }

        }

        // ---------------- small message helpers used by all forms ----------------
        public static void Warn(string message, Control controlToFocus)
        {
            MessageBox.Show(message, "Please check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (controlToFocus != null) controlToFocus.Focus();
        }

        public static void ShowError(Exception ex)
        {
            MessageBox.Show("Something went wrong:\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void Info(string message)
        {
            MessageBox.Show(message, "Car Rental Management System", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Confirm(string message)
        {
            return MessageBox.Show(message, "Please confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}

namespace CarRentalManagementSystem
{
    /// <summary>
    /// Runs several SQL commands as ONE transaction. If Commit() is not called, everything is rolled back.
    /// Used for business operations such as issuing a car or processing a return.
    /// </summary>
    public sealed class UnitOfWork : System.IDisposable
    {
        private readonly Microsoft.Data.SqlClient.SqlConnection _con;
        private readonly Microsoft.Data.SqlClient.SqlTransaction _tx;

        public UnitOfWork()
        {
            _con = new Microsoft.Data.SqlClient.SqlConnection(DatabaseHelper.ConnectionString);
            _con.Open();
            _tx = _con.BeginTransaction();
        }

        public int Execute(string sql, params Microsoft.Data.SqlClient.SqlParameter[] parameters)
        {
            using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, _con, _tx))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        public object Scalar(string sql, params Microsoft.Data.SqlClient.SqlParameter[] parameters)
        {
            using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, _con, _tx))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteScalar();
            }
        }

        public int Insert(string sqlWithoutSelect, params Microsoft.Data.SqlClient.SqlParameter[] parameters)
        {
            return System.Convert.ToInt32(Scalar(sqlWithoutSelect + "; SELECT CAST(SCOPE_IDENTITY() AS INT);", parameters));
        }

        public System.Data.DataTable GetTable(string sql, params Microsoft.Data.SqlClient.SqlParameter[] parameters)
        {
            using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, _con, _tx))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                System.Data.DataTable table = new System.Data.DataTable();
                using (var adapter = new Microsoft.Data.SqlClient.SqlDataAdapter(cmd)) adapter.Fill(table);
                return table;
            }
        }

        public void Commit() { _tx.Commit(); }

        public void Dispose()
        {
            _tx.Dispose();      // rolls back when Commit() was not called
            _con.Dispose();
        }
    }
}
