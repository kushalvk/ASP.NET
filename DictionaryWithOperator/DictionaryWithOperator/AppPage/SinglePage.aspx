<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SinglePage.aspx.cs" Inherits="DictionaryWithOperator.AppPage.SinglePage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div>
                <asp:Label ID="lblnum1" runat="server" Text="Enter no :- " AssociatedControlID="txtNum1" />
                <asp:TextBox ID="txtNum1" runat="server" TextMode="Number" />
                <asp:Label ID="lblError1" runat="server" ForeColor="Red" Font-Bold="true" />
            </div>
            <br />
            <div>
                <asp:Label ID="lblnum2" runat="server" Text="Enter no :- " AssociatedControlID="txtNum2" />
                <asp:TextBox ID="txtNum2" runat="server" TextMode="Number" />
                <asp:Label ID="lblError2" runat="server" ForeColor="Red" Font-Bold="true" />
            </div>
            <br />
            <div>
                <asp:Label ID="lblOperatoon" runat="server" Text="Select Operation :-"/>
                <asp:DropDownList ID="Operatore" runat="server">
                    <asp:ListItem Value="0" Text="Add" Selected="True" />
                    <asp:ListItem Value="1" Text="Sub" />
                    <asp:ListItem Value="2" Text="Mul" />
                    <asp:ListItem Value="3" Text="Div" />
                    <asp:ListItem Value="4" Text="Max" />
                    <asp:ListItem Value="5" Text="Min" />
                </asp:DropDownList>
            </div>
            <br />
            <div>
                <asp:Button ID="btnclick" runat="server" Text="Click" OnClick="btnclick_Click" />
            </div>
            <br />
            <div>
                <asp:Label ID="lblResult" runat="server" />
            </div>
        </div>
    </form>
</body>
</html>
