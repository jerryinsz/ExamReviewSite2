<%@ Page Language="C#" AutoEventWireup="true" CodeFile="QuizSelect.aspx.cs" Inherits="QuizSelect" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="UTF-8">
    <title>选择刷题</title>
    <style>
        .box{width:400px;margin:80px auto;padding:30px;border:1px solid #eee;border-radius:8px;}
        .item{margin:15px 0;}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="box">
            <h2 style="text-align:center">开始刷题</h2>
            <div class="item">
                选择科目：
                <asp:DropDownList ID="ddlSubject" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSubject_SelectedIndexChanged">
                    <asp:ListItem Value="HTML">HTML</asp:ListItem>
                    <asp:ListItem Value="JavaScript">JavaScript</asp:ListItem>
                    <asp:ListItem Value="C#">C#</asp:ListItem>
                    <asp:ListItem Value="ASP.NET">ASP.NET</asp:ListItem>
                    <asp:ListItem Value="SQL">SQL数据库</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="item">
                选择题型：
                <asp:DropDownList ID="ddlType" runat="server">
                    <asp:ListItem Value="single">单选题</asp:ListItem>
                    <asp:ListItem Value="judge">判断题</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="item">
                题目数量：
                <asp:DropDownList ID="ddlCount" runat="server"></asp:DropDownList>
            </div>
            <div class="item" style="text-align:center">
                <asp:Button ID="btnStart" runat="server" Text="开始答题" OnClick="btnStart_Click" />
            </div>
            <asp:Label ID="lblTip" runat="server" ForeColor="Red"></asp:Label>
        </div>
    </form>
</body>
</html>