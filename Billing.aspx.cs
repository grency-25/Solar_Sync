using System;
using System.Data;
using System.Data.SqlClient;
using SolarSync.Common;

namespace SolarSync
{
    public partial class Billing : CustomerPage
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) LoadInvoices(); }
        private void LoadInvoices()
        {
            const string sql = @"SELECT i.InvoiceNumber, p.ProjectName, i.InvoiceDate,
                                        i.TotalAmount, i.PaymentStatus, latestPayment.PaymentDate
                                 FROM Invoices i
                                 INNER JOIN Projects p ON p.ProjectID = i.ProjectID
                                 OUTER APPLY
                                 (
                                     SELECT TOP 1 PaymentDate
                                     FROM Payments
                                     WHERE InvoiceID = i.InvoiceID
                                     ORDER BY PaymentDate DESC, PaymentID DESC
                                 ) latestPayment
                                 WHERE i.CustomerID = @CustomerID AND p.CustomerID = @CustomerID
                                 ORDER BY i.InvoiceDate DESC";
            using (SqlConnection connection = DbHelper.GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(DbHelper.CreateCommand(connection, sql,
                new SqlParameter("@CustomerID", SqlDbType.Int) { Value = CustomerId })))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                InvoicesGrid.DataSource = table;
                InvoicesGrid.DataBind();
            }
        }
    }
}
