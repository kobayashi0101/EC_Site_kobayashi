<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminProductList.aspx.cs" Inherits="EC_Site_kobayashi.Views.AdminProductList" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>商品一覧管理</title>
    <link rel="stylesheet" href="/CSS/common.css" />
    <link rel="stylesheet" href="/CSS/user.css" />
</head>
<body>
    <form id="form1" runat="server">

        <h2>商品一覧管理</h2>

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>

        <br /><br />

        <a href="/Views/Admin.aspx">管理者トップへ戻る</a>
        |
        <a href="/Views/AdminProductAdd.aspx">商品を登録する</a>

        <br /><br />

        <asp:GridView ID="gvProducts" runat="server"
            AutoGenerateColumns="False"
            OnRowCommand="gvProducts_RowCommand">

            <Columns>
                <asp:BoundField DataField="ProductId" HeaderText="商品ID" />
                <asp:BoundField DataField="ProductName" HeaderText="商品名" />
                <asp:BoundField DataField="Price" HeaderText="価格" />
                <asp:BoundField DataField="Stock" HeaderText="在庫" />
                <asp:BoundField DataField="Description" HeaderText="説明" />
                <asp:BoundField DataField="ImageUrl" HeaderText="画像パス" />

                <asp:TemplateField HeaderText="編集">
                    <ItemTemplate>
                        <a href='/Views/AdminProductEdit.aspx?id=<%# Eval("ProductId") %>'>編集</a>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="削除">
                    <ItemTemplate>
                        <asp:Button ID="btnDelete" runat="server"
                            Text="削除"
                            CommandName="DeleteProduct"
                            CommandArgument='<%# Eval("ProductId") %>'
                            OnClientClick="return confirm('本当に削除しますか？');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>

        </asp:GridView>

    </form>
</body>
</html>