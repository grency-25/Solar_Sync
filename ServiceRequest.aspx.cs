using System;
using System.Data;
using System.Data.SqlClient;
using SolarSync.Common;

namespace SolarSync
{
    public partial class ServiceRequest : CustomerPage
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) { LoadProjects(); LoadRequests(); } }
        private void LoadProjects()
        {
            const string sql = "SELECT ProjectID, ProjectName FROM Projects WHERE CustomerID = @CustomerID ORDER BY ProjectName";
            using (SqlConnection connection = DbHelper.GetConnection()) using (SqlDataAdapter adapter = new SqlDataAdapter(DbHelper.CreateCommand(connection, sql, new SqlParameter("@CustomerID", CustomerId))))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                ProjectDropDown.DataSource = table;
                ProjectDropDown.DataTextField = "ProjectName";
                ProjectDropDown.DataValueField = "ProjectID";
                ProjectDropDown.DataBind();
                ProjectDropDown.Items.Insert(0, new System.Web.UI.WebControls.ListItem(
                    table.Rows.Count == 0 ? "No projects are currently assigned to your account" : "-- Select project --", string.Empty));
                ProjectDropDown.Enabled = table.Rows.Count > 0;
                SubmitButton.Enabled = table.Rows.Count > 0;
                ProjectMessageLabel.Text = table.Rows.Count == 0
                    ? "A service request requires an existing project. Please contact support if a project should be linked to your account."
                    : string.Empty;
            }
        }
        private void LoadRequests()
        {
            const string sql = "SELECT sr.ServiceRequestID, p.ProjectName, sr.ServiceType, sr.IssueDescription, sr.Status, sr.CreatedDate FROM ServiceRequests sr INNER JOIN Projects p ON p.ProjectID = sr.ProjectID WHERE sr.CustomerID = @CustomerID ORDER BY sr.CreatedDate DESC";
            using (SqlConnection connection = DbHelper.GetConnection()) using (SqlDataAdapter adapter = new SqlDataAdapter(DbHelper.CreateCommand(connection, sql, new SqlParameter("@CustomerID", CustomerId)))) { DataTable table = new DataTable(); adapter.Fill(table); RequestsGrid.DataSource = table; RequestsGrid.DataBind(); }
        }
        protected void SubmitButton_Click(object sender, EventArgs e)
        {
            Page.Validate("Service");
            string issueDescription = IssueTextBox.Text.Trim();
            if (!Page.IsValid || issueDescription.Length == 0 || issueDescription.Length > 2000)
            {
                ShowMessage(MessageLabel, "Enter a description of up to 2,000 characters.", false);
                return;
            }

            string serviceType = ServiceTypeDropDown.SelectedValue;
            if (serviceType != "Maintenance" && serviceType != "Repair" && serviceType != "Inspection")
            {
                ShowMessage(MessageLabel, "Select a valid service type.", false);
                return;
            }

            int projectId;
            if (!int.TryParse(ProjectDropDown.SelectedValue, out projectId) || projectId <= 0)
            {
                ShowMessage(MessageLabel, "Select one of your projects.", false);
                return;
            }

            const string sql = "INSERT INTO ServiceRequests (CustomerID, ProjectID, ServiceType, IssueDescription) SELECT @CustomerID, ProjectID, @ServiceType, @IssueDescription FROM Projects WHERE ProjectID = @ProjectID AND CustomerID = @CustomerID";
            try
            {
                using (SqlConnection connection = DbHelper.GetConnection())
                using (SqlCommand command = DbHelper.CreateCommand(connection, sql,
                    new SqlParameter("@CustomerID", SqlDbType.Int) { Value = CustomerId },
                    new SqlParameter("@ProjectID", SqlDbType.Int) { Value = projectId },
                    new SqlParameter("@ServiceType", SqlDbType.NVarChar, 200) { Value = serviceType },
                    new SqlParameter("@IssueDescription", SqlDbType.NVarChar, 2000) { Value = issueDescription }))
                {
                    connection.Open();
                    if (command.ExecuteNonQuery() != 1)
                    {
                        ShowMessage(MessageLabel, "The selected project is not available.", false);
                        return;
                    }
                }
            }
            catch (SqlException)
            {
                ShowMessage(MessageLabel, "The service request could not be submitted. Please try again.", false);
                return;
            }

            ShowMessage(MessageLabel, "Service request submitted.", true);
            IssueTextBox.Text = string.Empty;
            LoadRequests();
        }
    }
}
