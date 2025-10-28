<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="NumberOperation.aspx.cs" Inherits="ArithmeticOperation.AppPage.NumberOperation" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <center>
        <form id="form1" runat="server">
            <div>
                <h1>Arithmatic Operation</h1>
            </div>
            <br />
            <div>
                <asp:Label ID="lblNum1" runat="server" Text="Number 1: " AssociatedControlID="txtNum1" />
                <asp:TextBox ID="txtNum1" runat="server" />
            </div>
            <br />
            <div>
                <asp:Label ID="Label1" runat="server" Text="Number 2: " AssociatedControlID="txtNum2" />
                <asp:TextBox ID="txtNum2" runat="server" />
            </div>
            <br />
            <div>
                <asp:Button ID="btnAddition" runat="server" Text="+" OnClick="btnAddition_Click" />
                <asp:Button ID="btnSubtraction" runat="server" Text="-" OnClick="btnSubtraction_Click" />
                <asp:Button ID="Multiplication" runat="server" Text="*" OnClick="Multiplication_Click" />
                <asp:Button ID="Division" runat="server" Text="/" OnClick="Division_Click" />
            </div>
            <br />
            <div>
                <asp:Label ID="lblAns" runat="server" Text="Result : " />
                <asp:TextBox ID="txtAns" runat="server" ReadOnly="true" />
            </div>
            <br />
            <div>
                <asp:Label ID="lblError" runat="server" ForeColor="Red" Font-Bold="true"/>
            </div>
        </form>
    </center>
</body>
</html>
