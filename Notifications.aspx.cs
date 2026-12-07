using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using SolarSync.Common;

namespace SolarSync
{
    public partial class Notifications : CustomerPage
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) LoadNotifications(); }
        private void LoadNotifications()
        {
            const string sql = @"SELECT NotificationID, Message, CreatedDate, IsRead,
                                        CASE WHEN IsRead = 1 THEN 'Read' ELSE 'Unread' END AS ReadStatus
                                 FROM Notifications
                                 WHERE CustomerID = @CustomerID
                                 ORDER BY CreatedDate DESC";
            using (SqlConnection connection = DbHelper.GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(DbHelper.CreateCommand(connection, sql,
                new SqlParameter("@CustomerID", SqlDbType.Int) { Value = CustomerId })))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                NotificationsGrid.DataSource = table;
                NotificationsGrid.DataBind();
            }
        }

        protected void NotificationsGrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ReadNotification")
                return;

            int notificationId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out notificationId) || notificationId <= 0)
            {
                ShowMessage(MessageLabel, "The selected notification is invalid.", false);
                return;
            }

            const string sql = @"UPDATE Notifications
                                 SET IsRead = 1
                                 WHERE NotificationID = @NotificationID AND CustomerID = @CustomerID";
            using (SqlConnection connection = DbHelper.GetConnection())
            using (SqlCommand command = DbHelper.CreateCommand(connection, sql,
                new SqlParameter("@NotificationID", SqlDbType.Int) { Value = notificationId },
                new SqlParameter("@CustomerID", SqlDbType.Int) { Value = CustomerId }))
            {
                connection.Open();
                if (command.ExecuteNonQuery() != 1)
                {
                    ShowMessage(MessageLabel, "Notification not found.", false);
                    return;
                }
            }

            LoadNotifications();
            ShowMessage(MessageLabel, "Notification marked as read.", true);
        }
    }
}
