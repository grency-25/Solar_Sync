using System;
using System.Data;
using System.Data.SqlClient;
using SolarSync.Common;

namespace SolarSync
{
    public partial class Support : CustomerPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadRequests();
        }

        private void LoadRequests()
        {
            const string sql = "SELECT Subject, Message, Status, CreatedDate FROM SupportRequests WHERE CustomerID = @CustomerID ORDER BY CreatedDate DESC";
            using (SqlConnection connection = DbHelper.GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(DbHelper.CreateCommand(connection, sql,
                new SqlParameter("@CustomerID", SqlDbType.Int) { Value = CustomerId })))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                SupportGrid.DataSource = table;
                SupportGrid.DataBind();
            }
        }

        protected void SubmitButton_Click(object sender, EventArgs e)
        {
            Page.Validate("Support");
            string subject = SubjectTextBox.Text.Trim();
            string message = SupportMessageTextBox.Text.Trim();
            if (!Page.IsValid || subject.Length > 200 || message.Length > 2000)
                return;

            const string sql = "INSERT INTO SupportRequests (CustomerID, Subject, Message) VALUES (@CustomerID, @Subject, @Message)";
            try
            {
                using (SqlConnection connection = DbHelper.GetConnection())
                using (SqlCommand command = DbHelper.CreateCommand(connection, sql,
                    new SqlParameter("@CustomerID", SqlDbType.Int) { Value = CustomerId },
                    new SqlParameter("@Subject", SqlDbType.NVarChar, 200) { Value = subject },
                    new SqlParameter("@Message", SqlDbType.NVarChar, 2000) { Value = message }))
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                ShowMessage(MessageLabel, "Your support request could not be submitted. Please try again.", false);
                return;
            }

            SubjectTextBox.Text = string.Empty;
            SupportMessageTextBox.Text = string.Empty;
            ShowMessage(MessageLabel, "Your support request was sent.", true);
            LoadRequests();
        }
    }
}
