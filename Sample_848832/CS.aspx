<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CS.aspx.cs" Inherits="CS" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:GridView ID="Grdmalek" runat="server" AutoGenerateColumns="false">
            <Columns>
                <asp:TemplateField ItemStyle-Width="200px" ItemStyle-VerticalAlign="Middle" ShowHeader="true"
                    HeaderText="MalkeMobile">
                    <ItemTemplate>
                        <asp:Label ID="LblNamemalek" runat="server" Text='<%#Eval("MalkeMobile").ToString()%>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-Width="200px" ItemStyle-VerticalAlign="Middle" ShowHeader="true"
                    HeaderText="Id">
                    <ItemTemplate>
                        <asp:Label ID="LblIdmalek" runat="server" Text='<%#Eval("id").ToString()%>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:Button ID="btnInsert" runat="server" Text="Insert" OnClick="Insert" />
    </div>
    </form>
</body>
</html>
