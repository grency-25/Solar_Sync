using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using SolarSync.Common;

namespace SolarSync
{
    public partial class Profile : CustomerPage
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) LoadProfile(); }
        private void LoadProfile() { const string sql = "SELECT c.FullName, u.Email, c.Phone, c.Address FROM Customers c INNER JOIN Users u ON u.UserID = c.UserID WHERE c.CustomerID = @CustomerID"; using (SqlConnection connection = DbHelper.GetConnection()) using (SqlCommand command = DbHelper.CreateCommand(connection, sql, new SqlParameter("@CustomerID", CustomerId))) { connection.Open(); using (SqlDataReader reader = command.ExecuteReader()) if (reader.Read()) { NameTextBox.Text = Convert.ToString(reader["FullName"]); EmailTextBox.Text = Convert.ToString(reader["Email"]); ConfirmEmailTextBox.Text = EmailTextBox.Text; PhoneTextBox.Text = Convert.ToString(reader["Phone"]); AddressTextBox.Text = Convert.ToString(reader["Address"]); } } }
        protected void ProfileCustomValidator_ServerValidate(object source, ServerValidateEventArgs args)
        {
            int nameLength = (args.Value ?? string.Empty).Trim().Length;
            args.IsValid = nameLength >= 2 && nameLength <= 120;
        }

        protected void SaveButton_Click(object sender, EventArgs e)
        {
            Page.Validate("Profile");
            if (!Page.IsValid)
                return;

            const string customerSql = @"UPDATE Customers
                                         SET FullName = @FullName, Phone = @Phone, Address = @Address
                                         WHERE CustomerID = @CustomerID AND UserID = @UserID";
            const string userSql = @"UPDATE Users
                                    SET FullName = @FullName, Phone = @Phone, Address = @Address
                                    WHERE UserID = @UserID";
            string fullName = NameTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();
            string address = AddressTextBox.Text.Trim();
            object phoneValue = string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone;
            object addressValue = string.IsNullOrWhiteSpace(address) ? (object)DBNull.Value : address;

            try
            {
                using (SqlConnection connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        using (SqlCommand command = DbHelper.CreateCommand(connection, customerSql,
                            new SqlParameter("@FullName", SqlDbType.NVarChar, 120) { Value = fullName },
                            new SqlParameter("@Phone", SqlDbType.NVarChar, 30) { Value = phoneValue },
                            new SqlParameter("@Address", SqlDbType.NVarChar, 300) { Value = addressValue },
                            new SqlParameter("@CustomerID", SqlDbType.Int) { Value = CustomerId },
                            new SqlParameter("@UserID", SqlDbType.Int) { Value = UserId }))
                        {
                            command.Transaction = transaction;
                            if (command.ExecuteNonQuery() != 1)
                            {
                                transaction.Rollback();
                                ShowMessage(MessageLabel, "Profile could not be updated.", false);
                                return;
                            }
                        }

                        using (SqlCommand command = DbHelper.CreateCommand(connection, userSql,
                            new SqlParameter("@FullName", SqlDbType.NVarChar, 120) { Value = fullName },
                            new SqlParameter("@Phone", SqlDbType.NVarChar, 30) { Value = phoneValue },
                            new SqlParameter("@Address", SqlDbType.NVarChar, 300) { Value = addressValue },
                            new SqlParameter("@UserID", SqlDbType.Int) { Value = UserId }))
                        {
                            command.Transaction = transaction;
                            if (command.ExecuteNonQuery() != 1)
                            {
                                transaction.Rollback();
                                ShowMessage(MessageLabel, "Profile could not be updated.", false);
                                return;
                            }
                        }

                        transaction.Commit();
                    }
                }
            }
            catch (SqlException)
            {
                ShowMessage(MessageLabel, "Profile could not be updated. Please try again.", false);
                return;
            }

            Session["FullName"] = fullName;
            Session["CustomerName"] = fullName;
            ShowMessage(MessageLabel, "Profile updated successfully.", true);
        }
    }
}
