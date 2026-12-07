using System;
using System.Web;
using System.Web.UI;

namespace SolarSync
{
    public partial class CustomerMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CustomerNameLiteral.Text = HttpUtility.HtmlEncode(Convert.ToString(Session["CustomerName"]));
        }

        protected void LogoutButton_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Public/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
