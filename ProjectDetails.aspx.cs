using System;
using System.Data;
using System.Data.SqlClient;
using SolarSync.Common;

namespace SolarSync
{
    public partial class ProjectDetails : CustomerPage
    {
        private int ProjectId
        {
            get
            {
                int projectId;
                return int.TryParse(Request.QueryString["projectId"], out projectId) && projectId > 0
                    ? projectId
                    : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadProject();
        }

        private void LoadProject()
        {
            if (ProjectId == 0 || !IsOwnedProject(ProjectId))
            {
                ShowMessage(MessageLabel, "Project not found.", false);
                return;
            }

            const string sql = "SELECT ProjectName, Location, SystemCapacity, InstallationDate, Status, AssignedTechnician, InstallationDetails, ProgressNotes FROM Projects WHERE ProjectID = @ProjectID AND CustomerID = @CustomerID";
            using (SqlConnection connection = DbHelper.GetConnection())
            using (SqlCommand command = DbHelper.CreateCommand(connection, sql, new SqlParameter("@ProjectID", ProjectId), new SqlParameter("@CustomerID", CustomerId)))
            {
                connection.Open(); using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        ProjectNameLabel.Text = Server.HtmlEncode(Convert.ToString(reader["ProjectName"])); LocationLabel.Text = Server.HtmlEncode(Convert.ToString(reader["Location"])); CapacityLabel.Text = Convert.ToString(reader["SystemCapacity"]) + " kW"; StatusLabel.Text = Server.HtmlEncode(Convert.ToString(reader["Status"])); InstallationDateLabel.Text = reader["InstallationDate"] == DBNull.Value ? "Not scheduled" : Convert.ToDateTime(reader["InstallationDate"]).ToString("dd MMM yyyy"); TechnicianLabel.Text = Server.HtmlEncode(Convert.ToString(reader["AssignedTechnician"])); InstallationDetailsLabel.Text = Server.HtmlEncode(Convert.ToString(reader["InstallationDetails"])); ProgressNotesLabel.Text = Server.HtmlEncode(Convert.ToString(reader["ProgressNotes"]));
                    }
                }
            }
        }
    }
}
