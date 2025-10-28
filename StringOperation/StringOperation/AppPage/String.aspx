<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="String.aspx.cs" Inherits="StringOperation.AppPage.String" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div>
                <asp:Label ID="lblStr" runat="server" Text="Enter String:- " AssociatedControlID="txtStr" />
                <asp:TextBox ID="txtStr" runat="server" />
                <asp:Label ID="lblError" runat="server" ForeColor="Red" Font-Bold="true" />
            </div>
            <div>
                <asp:RadioButton ID="rdobtnUppercase" runat="server" Checked="true" GroupName="String" Text="Uppercase" /><br />
                <asp:RadioButton ID="rdobtnLowercase" runat="server" GroupName="String" Text="Lowercase" /><br />
                <asp:RadioButton ID="rdobtnRightFiveCharacter" runat="server" GroupName="String" Text="Right 5 Charecter" /><br />
                <asp:RadioButton ID="rdobtnLeftFiveCharecter" runat="server" GroupName="String" Text="Left 5 Charecter" /><br />
            </div>
            <br />
            <div>
                <asp:Button ID="btnClick" runat="server" OnClick="btnClick_Click" Text="Click" />
            </div>
            <br />
            <div>
                <asp:Label ID="lblOutput" runat="server" Text="Result:- " />
                <asp:TextBox ID="txtOutput" runat="server" ReadOnly="true" />
            </div>
        </div>
    </form>
</body>
</html>
