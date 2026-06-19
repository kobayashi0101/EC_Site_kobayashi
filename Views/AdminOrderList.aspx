<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminOrderList.aspx.cs" Inherits="EC_Site_kobayashi.Views.AdminOrderList" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>購入された商品一覧</title>
    <link rel="stylesheet" href="/CSS/common.css" />
    <link rel="stylesheet" href="/CSS/user.css" />
</head>
<body>
    <form id="form1" runat="server">

        <h2>購入された商品一覧</h2>

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>

        <br /><br />

        <asp:GridView
            ID="gvOrders"
            runat="server"
            AutoGenerateColumns="False"
            BorderWidth="1"
            CellPadding="8">
            <Columns>
                <asp:BoundField DataField="OrderId" HeaderText="注文ID" />
                <asp:BoundField DataField="CustomerName" HeaderText="購入者名" />
                <asp:BoundField DataField="CustomerPhone" HeaderText="電話番号" />
                <asp:BoundField DataField="CustomerEmail" HeaderText="メールアドレス" />
                <asp:BoundField DataField="ProductName" HeaderText="商品名" />
                <asp:BoundField DataField="Price" HeaderText="単価" />
                <asp:BoundField DataField="Quantity" HeaderText="数量" />
                <asp:BoundField DataField="Subtotal" HeaderText="小計" />
                <asp:BoundField DataField="TotalAmount" HeaderText="合計金額" />
                <asp:BoundField DataField="OrderDate" HeaderText="購入日時" />
            </Columns>
        </asp:GridView>

        <br /><br />

        <a href="/Views/Admin.aspx">管理者トップへ戻る</a>

    </form>
</body>
</html>