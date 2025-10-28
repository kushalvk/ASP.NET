<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Number.aspx.cs" Inherits="NumberOpretion.AppPage.Number" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div>
                <asp:Label ID="lblNum" runat="server" Text="Enter a Number :- " AssociatedControlID="txtNum" />
                <asp:TextBox ID="txtNum" runat="server" TextMode="Number" />
                <asp:Label ID="lblError" runat="server" ForeColor="Red" Font-Bold="true" />
            </div>

            <div>
                <asp:RadioButton ID="rdobtnOddEven" runat="server" GroupName="check" Checked="true" Text="Odd & Even" /><br />
                <asp:RadioButton ID="rdobtnPositiveNagative" runat="server" GroupName="check" Text="Positive or Nagative" /><br />
                <asp:RadioButton ID="rdobtnSQure" runat="server" GroupName="check" Text="Square" /><br />
                <asp:RadioButton ID="rdobtnFactorial" runat="server" GroupName="check" Text="Factorial" /><br />
            </div>

            <div>
                <asp:Button ID="btnClick" runat="server" OnClick="btnClick_Click" Text="Click" />
            </div>

            <div>
                <asp:Label ID="lblAns" runat="server" Text="Answer :- " />
                <asp:TextBox ID="txtAns" runat="server" ReadOnly="true" />
            </div>
        </div>
    </form>
</body>
</html>
