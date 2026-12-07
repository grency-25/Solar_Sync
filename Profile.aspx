<%@ Page Title="Profile" Language="C#" MasterPageFile="~/Customer/Customer.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="SolarSync.Profile" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">My Profile</h1>
    <asp:Label ID="MessageLabel" runat="server" />
    <div class="card p-4">
        <div class="mb-3">
            <label for="NameTextBox">Full name</label>
            <asp:TextBox ID="NameTextBox" runat="server" CssClass="form-control" MaxLength="120" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="NameTextBox" ErrorMessage="Name is required." ValidationGroup="Profile" CssClass="text-danger" Display="Dynamic" />
        </div>
        <div class="mb-3">
            <label for="EmailTextBox">Email</label>
            <asp:TextBox ID="EmailTextBox" runat="server" ReadOnly="true" CssClass="form-control" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="EmailTextBox" ValidationExpression="^[^\s@]+@[^\s@]+\.[^\s@]+$" ErrorMessage="Enter a valid email address." ValidationGroup="Profile" CssClass="text-danger" Display="Dynamic" />
        </div>
        <div class="mb-3">
            <label for="ConfirmEmailTextBox">Confirm email</label>
            <asp:TextBox ID="ConfirmEmailTextBox" runat="server" ReadOnly="true" CssClass="form-control" />
            <asp:CompareValidator runat="server" ControlToValidate="ConfirmEmailTextBox" ControlToCompare="EmailTextBox" ErrorMessage="Email values must match." ValidationGroup="Profile" CssClass="text-danger" Display="Dynamic" />
        </div>
        <div class="mb-3">
            <label for="PhoneTextBox">Phone</label>
            <asp:TextBox ID="PhoneTextBox" runat="server" CssClass="form-control" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="PhoneTextBox" ValidationExpression="^[0-9+()\-\s]{7,20}$" ErrorMessage="Enter a valid phone number." ValidationGroup="Profile" CssClass="text-danger" Display="Dynamic" />
        </div>
        <div class="mb-3">
            <label for="AddressTextBox">Address</label>
            <asp:TextBox ID="AddressTextBox" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" MaxLength="300" />
        </div>
        <asp:CustomValidator ID="ProfileCustomValidator" runat="server" ControlToValidate="NameTextBox" OnServerValidate="ProfileCustomValidator_ServerValidate" ErrorMessage="Name must be between 2 and 120 characters." ValidationGroup="Profile" CssClass="text-danger" Display="Dynamic" />
        <asp:Button ID="SaveButton" runat="server" Text="Save Profile" CssClass="btn btn-warning" ValidationGroup="Profile" OnClick="SaveButton_Click" />
        <asp:ValidationSummary runat="server" ValidationGroup="Profile" CssClass="text-danger mt-2" />
    </div>
</asp:Content>
