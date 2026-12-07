using System;
using System.Data;
using System.Data.SqlClient;
using SolarSync.Common;

namespace SolarSync
{
    public partial class MyProjects : CustomerPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                const string sql = "SELECT ProjectID, ProjectName, Location, SystemCapacity, InstallationDate, CreatedDate, Status FROM Projects WHERE CustomerID = @CustomerID ORDER BY CreatedDate DESC";
                using (SqlConnection connection = DbHelper.GetConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter(DbHelper.CreateCommand(connection, sql, new SqlParameter("@CustomerID", CustomerId))))
                {
                    DataTable table = new DataTable(); adapter.Fill(table); ProjectsGrid.DataSource = table; ProjectsGrid.DataBind();
                }
            }
        }
    }
}
