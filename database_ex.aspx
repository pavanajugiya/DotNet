<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="database_ex.aspx.cs" Inherits="sql_ex.database_ex" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Student Management</h2>

    ID:
    <asp:TextBox ID="txtId" runat="server"></asp:TextBox>
    <br /><br />

    Name:
    <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
    <br /><br />

    Email:
    <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
    <br /><br />

    Course:
    <asp:TextBox ID="txtCourse" runat="server"></asp:TextBox>
    <br /><br />

    <asp:Button ID="btnInsert" runat="server"
        Text="Insert" OnClick="btnInsert_Click" />

    <asp:Button ID="btnUpdate" runat="server"
        Text="Update" OnClick="btnUpdate_Click" />

    <asp:Button ID="btnDelete" runat="server"
        Text="Delete" OnClick="btnDelete_Click" />

    <asp:Button ID="btnDisplay" runat="server"
        Text="Display" OnClick="btnDisplay_Click" />

    <br /><br />

    <asp:GridView ID="GridView1" runat="server"
        AutoGenerateColumns="true">
    </asp:GridView>
     

    </form>
</body>
</html>
