<%@ Page Title="Billing" Language="C#" MasterPageFile="~/Customer/Customer.Master" AutoEventWireup="true" CodeBehind="Billing.aspx.cs" Inherits="SolarSync.Billing" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Billing</h1>
    <div class="card p-3">
        <asp:GridView ID="InvoicesGrid" runat="server" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No invoices found.">
            <Columns>
                <asp:BoundField DataField="InvoiceNumber" HeaderText="Invoice Number" />
                <asp:BoundField DataField="ProjectName" HeaderText="Project" />
                <asp:BoundField DataField="InvoiceDate" HeaderText="Invoice Date" DataFormatString="{0:dd MMM yyyy}" />
                <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount" DataFormatString="{0:C2}" />
                <asp:BoundField DataField="PaymentStatus" HeaderText="Payment Status" />
                <asp:BoundField DataField="PaymentDate" HeaderText="Payment Date" DataFormatString="{0:dd MMM yyyy}" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
