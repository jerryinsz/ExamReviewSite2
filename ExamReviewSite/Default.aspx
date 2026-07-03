<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="UTF-8">
    <title>期末备考首页</title>
    <style>
        *{margin:0;padding:0;}
        header{height:60px;background:#2c3e50;color:#fff;line-height:60px;padding:0 20px;}
        header a{color:#fff;margin:0 15px;text-decoration:none;}
        .container{display:flex;margin:20px;}
        aside{width:200px;border-right:1px solid #ccc;padding-right:20px;}
        aside ul{list-style:none;}
        aside li{margin:10px 0;}
        main{flex:1;padding-left:20px;}
        .subject-card{display:inline-block;width:180px;padding:20px;border:1px solid #eee;margin:10px;border-radius:5px;}
        footer{text-align:center;padding:20px;color:#666;border-top:1px solid #eee;margin-top:30px;}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- HTML语义化标签：头部 -->
        <header>
            <span style="font-size:20px;font-weight:bold">期末备考系统</span>
            <span style="float:right">
                <asp:Literal ID="ltUser" runat="server"></asp:Literal>
                <a href="Default.aspx">首页</a>
                <a href="ArticleList.aspx">复习资料</a>
                <a href="QuizSelect.aspx">在线刷题</a>
                <a href="WrongBook.aspx">错题本</a>
                <a href="Import.aspx">批量导入</a>
                <asp:LinkButton ID="lbLogout" runat="server" OnClick="lbLogout_Click" Visible="false">退出登录</asp:LinkButton>
            </span>
        </header>

        <div class="container">
            <!-- 侧边栏 -->
            <aside>
                <h3>科目分类</h3>
                <ul>
                    <li><a href="ArticleList.aspx?subject=HTML">HTML</a></li>
                    <li><a href="ArticleList.aspx?subject=JavaScript">JavaScript</a></li>
                    <li><a href="ArticleList.aspx?subject=C%23">C#</a></li>
                    <li><a href="ArticleList.aspx?subject=ASP.NET">ASP.NET</a></li>
                    <li><a href="ArticleList.aspx?subject=SQL">SQL数据库</a></li>
                </ul>
            </aside>

            <!-- 主体内容 -->
            <main>
                <h2>全部科目概览</h2>
                <asp:Repeater ID="rptSubject" runat="server">
                    <ItemTemplate>
                        <div class="subject-card">
                            <h3><%# Eval("Subject") %></h3>
                            <p>资料数：<%# Eval("ArticleCount") %> 篇</p>
                            <p>题目数：<%# Eval("QCount") %> 道</p>
                            <a href='<%# "QuizSelect.aspx?subject=" + Server.UrlEncode(Eval("Subject").ToString()) %>'>去刷题</a>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </main>
        </div>

        <!-- 底部 -->
        <footer>
            网站总访问量：<asp:Label ID="lblCount" runat="server" Text="0"></asp:Label> 次
        </footer>
    </form>
</body>
</html>