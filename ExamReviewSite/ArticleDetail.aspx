<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ArticleDetail.aspx.cs" Inherits="ArticleDetail" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="UTF-8">
    <title>资料详情</title>
    <style>
        .container{width:800px;margin:30px auto;line-height:1.8;}
        .nav{margin:15px 0;}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="nav">
                <a href="ArticleList.aspx">返回列表</a>
                <span> | </span>
                <asp:HyperLink ID="hlPrev" runat="server" Visible="false">上一篇</asp:HyperLink>
                <span> | </span>
                <asp:HyperLink ID="hlNext" runat="server" Visible="false">下一篇</asp:HyperLink>
            </div>
            <h1><asp:Literal ID="ltTitle" runat="server"></asp:Literal></h1>
            <hr />
            <div class="content">
                <asp:Literal ID="ltContent" runat="server"></asp:Literal>
            </div>
        </div>
    </form>
</body>
</html>