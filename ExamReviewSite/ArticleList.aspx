<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ArticleList.aspx.cs" Inherits="ArticleList" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="UTF-8">
    <title>复习资料列表</title>
    <style>
        .container{width:900px;margin:30px auto;}
        .article-item{padding:15px;border-bottom:1px solid #eee;}
        .article-item h3{margin-bottom:8px;}
        .article-item a{color:#333;text-decoration:none;}
        .summary{color:#666;font-size:14px;}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2><asp:Literal ID="ltTitle" runat="server"></asp:Literal>复习资料</h2>
            <a href="Default.aspx">返回首页</a>
            <hr />
            <asp:Repeater ID="rptList" runat="server">
                <ItemTemplate>
                    <div class="article-item">
                        <h3><a href='<%# "ArticleDetail.aspx?id="+Eval("ArticleId") %>'><%# Eval("Title") %></a></h3>
                        <p class="summary"><%# Eval("Summary") %></p>
                        <span style="color:#999;font-size:12px;">发布时间：<%# Eval("AddTime","{0:yyyy-MM-dd}") %></span>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </form>
</body>
</html>