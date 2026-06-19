<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminProductEdit.aspx.cs" Inherits="EC_Site_kobayashi.Views.AdminProductEdit" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>商品編集</title>
    <link rel="stylesheet" href="/CSS/common.css" />
    <link rel="stylesheet" href="/CSS/user.css" />
</head>
<body>
    <form id="form1" runat="server" enctype="multipart/form-data">
        <h2>商品編集</h2>

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>

        <p>商品名</p>
        <asp:TextBox ID="txtProductName" runat="server"></asp:TextBox>

        <p>価格</p>
        <asp:TextBox ID="txtPrice" runat="server"></asp:TextBox>

        <p>在庫</p>
        <asp:TextBox ID="txtStock" runat="server"></asp:TextBox>

        <p>説明</p>
        <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="4"></asp:TextBox>

        <p>現在の画像</p>
        <asp:Image ID="imgCurrent" runat="server" Width="150px" />

        <p>画像ファイルを変更する場合のみ選択</p>
        <asp:FileUpload ID="fuImage" runat="server" />

        <asp:HiddenField ID="hfImageUrl" runat="server" />

        <br /><br />

        <asp:Button ID="btnUpdate" runat="server" Text="更新" OnClick="btnUpdate_Click" />

        <br /><br />

        <a href="/Views/AdminProductList.aspx">商品一覧へ戻る</a>
    </form>
</body>
</html>