<%@ Page Title="Notifications" Language="C#" MasterPageFile="~/Customer/Customer.Master" AutoEventWireup="true" CodeBehind="Notifications.aspx.cs" Inherits="SolarSync.Notifications" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Notifications</h1>
    <asp:Label ID="MessageLabel" runat="server" />
    <div class="card p-3">
        <asp:GridView ID="NotificationsGrid" runat="server" AutoGenerateColumns="false" DataKeyNames="NotificationID" CssClass="table" EmptyDataText="No notifications found." OnRowCommand="NotificationsGrid_RowCommand">
            <Columns>
                <asp:BoundField DataField="Message" HeaderText="Message" />
                <asp:BoundField DataField="CreatedDate" HeaderText="Date" DataFormatString="{0:dd MMM yyyy}" />
                <asp:BoundField DataField="ReadStatus" HeaderText="Status" />
                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <asp:LinkButton ID="MarkReadButton" runat="server" Text="Mark as read" CommandName="ReadNotification" CommandArgument='<%# Eval("NotificationID") %>' CssClass="btn btn-sm btn-warning" Visible='<%# !Convert.ToBoolean(Eval("IsRead")) %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
