<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Diretory.aspx.cs" Inherits="Calculater.AppPage.Diretory" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div>
                <asp:Label ID="lblNum1" runat="server" Text="Num1: " AssociatedControlID="txtNum1" />
                <asp:TextBox ID="txtNum1" TextMode="Number" runat="server" placeholder="Enter Number One" />
                <asp:Label ID="lblErr1" runat="server" ForeColor="Red" Font-Bold="true" />
            </div>
            <br />
            <div>
                <asp:Label ID="lblNum2" runat="server" Text="Num2: " AssociatedControlID="txtNum2" />
                <asp:TextBox ID="txtNum2" TextMode="Number" runat="server" placeholder="Enter Number Two" />
                <asp:Label ID="lblErr2" runat="server" ForeColor="Red" Font-Bold="true" />
            </div>
            <br />
            <div>
                <asp:DropDownList ID="drpArithmatic" runat="server" AutoPostBack="true" OnSelectedIndexChanged="drpArithmatic_SelectedIndexChanged">
                    <asp:ListItem Text="Addition" Value="0" Selected="True" />
                    <asp:ListItem Text="Subtraction" Value="1" />
                    <asp:ListItem Text="Multiplication" Value="2" />
                    <asp:ListItem Text="Divition" Value="3" />
                    <asp:ListItem Text="Modulars" Value="4" />
                </asp:DropDownList>
            </div>
            <br />
            <div>
                <asp:Button ID="btnClick" runat="server" Text="Click" OnClick="btnClick_Click" />
            </div>
            <br />
            <div>
                <asp:Label ID="lblAns" runat="server" ForeColor="Green" Font-Bold="true" />
            </div>
        </div>
    </form>
</body>
</html>
