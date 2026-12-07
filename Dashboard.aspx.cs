using System;
using System.Data;
using System.Data.SqlClient;
using SolarSync.Common;

namespace SolarSync
{
    public partial class Dashboard : CustomerPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadDashboard();
        }

        private void LoadDashboard()
        {
            const string countSql = @"SELECT
                                         (SELECT COUNT(1) FROM Projects WHERE CustomerID = @CustomerID) AS TotalProjects,
                                         (SELECT COUNT(1) FROM Projects WHERE CustomerID = @CustomerID AND Status = N'Pending') AS PendingProjects,
                                         (SELECT COUNT(1) FROM Projects WHERE CustomerID = @CustomerID AND Status = N'Completed') AS CompletedProjects,
                                         (SELECT COUNT(1) FROM ServiceRequests WHERE CustomerID = @CustomerID) AS ServiceRequests,
                                         (SELECT COUNT(1) FROM Invoices WHERE CustomerID = @CustomerID) AS Invoices,
                                         (SELECT COUNT(1) FROM Notifications WHERE CustomerID = @CustomerID) AS Notifications";
            const string projectsSql = "SELECT TOP 5 ProjectID, ProjectName, Location, Status FROM Projects WHERE CustomerID = @CustomerID ORDER BY ProjectID DESC";
            const string notificationsSql = "SELECT TOP 5 Message, CreatedDate FROM Notifications WHERE CustomerID = @CustomerID ORDER BY CreatedDate DESC";
            using (SqlConnection connection = DbHelper.GetConnection())
            {
                connection.Open();
                using (SqlCommand command = DbHelper.CreateCommand(connection, countSql, new SqlParameter("@CustomerID", CustomerId)))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        TotalProjectsLabel.Text = Convert.ToString(reader["TotalProjects"]);
                        PendingProjectsLabel.Text = Convert.ToString(reader["PendingProjects"]);
                        CompletedProjectsLabel.Text = Convert.ToString(reader["CompletedProjects"]);
                        ServiceRequestsLabel.Text = Convert.ToString(reader["ServiceRequests"]);
                        InvoicesLabel.Text = Convert.ToString(reader["Invoices"]);
                        NotificationsLabel.Text = Convert.ToString(reader["Notifications"]);
                    }
                }
                using (SqlDataAdapter adapter = new SqlDataAdapter(DbHelper.CreateCommand(connection, projectsSql, new SqlParameter("@CustomerID", CustomerId))))
                {
                    DataTable projects = new DataTable(); adapter.Fill(projects); RecentProjectsGrid.DataSource = projects; RecentProjectsGrid.DataBind();
                }
                using (SqlDataAdapter adapter = new SqlDataAdapter(DbHelper.CreateCommand(connection, notificationsSql, new SqlParameter("@CustomerID", CustomerId))))
                {
                    DataTable notifications = new DataTable();
                    adapter.Fill(notifications);
                    NotificationsRepeater.DataSource = notifications;
                    NotificationsRepeater.DataBind();
                    NoNotificationsPanel.Visible = notifications.Rows.Count == 0;
                }
            }
        }
    }
}
