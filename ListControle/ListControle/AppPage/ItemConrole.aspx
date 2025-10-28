<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ItemConrole.aspx.cs" Inherits="ListControle.AppPage.ItemConrole" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
             <div>
                <asp:Label ID="lblCity" Text="City: " runat="server" AssociatedControlID="txtCity" />
                <asp:TextBox ID="txtCity" runat="server" />
            </div>
            <br />
            <div>
                <asp:Button ID="btnCreateRdo" runat="server" OnClick="btnCreateRdo_Click" Text="Create Radio Button"/>
                <asp:Button ID="btnCreateCheck" runat="server" OnClick="btnCreateCheck_Click" Text="Create CheckBox"/>
                <asp:Button ID="btnOddSelection" runat="server" OnClick="btnOddSelection_Click" Text="Select Odd CheckBox"/>
                <asp:Button ID="btnEvenSelection" runat="server" OnClick="btnEvenSelection_Click" Text="Select Even CheckBox"/>
            </div>
            <br />
            <div>
                <asp:RadioButtonList ID="rdols" runat="server" />
                <br />
                <asp:CheckBoxList ID="chkls" runat="server" />
            </div>
            <br />
            <div>
                <asp:Button ID="btnSelectedRdo" runat="server" OnClick="btnSelectedRdo_Click" Text="Selected Radio Button"/>
                <asp:Button ID="btnSelectedchk" runat="server" OnClick="btnSelectedchk_Click" Text="Selected CheckBox" />
            </div>
            <br />
            <div>
                <asp:Label ID="lblOutput" runat="server" />
            </div>
        </div>
    </form>
</body>
</html>
