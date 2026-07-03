<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="UTF-8">
    <title>用户登录</title>
    <style>
        .login-box{width:350px;margin:80px auto;}
        .form-item{margin:15px 0;}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-box">
            <h2 style="text-align:center">期末备考系统登录</h2>
            <div class="form-item">
                用户名：<asp:TextBox ID="txtUserName" runat="server" Width="180px"></asp:TextBox>
            </div>
            <div class="form-item">
                密&nbsp;&nbsp;&nbsp;码：<asp:TextBox ID="txtPwd" runat="server" TextMode="Password" Width="180px"></asp:TextBox>
            </div>
            <div class="form-item">
                <asp:CheckBox ID="chkRemember" runat="server" Text="记住用户名7天" />
            </div>
            <div class="form-item" style="text-align:center">
                <asp:Button ID="btnLogin" runat="server" Text="登录" OnClick="btnLogin_Click" />
                <a href="Register.aspx">注册账号</a>
            </div>
            <asp:Label ID="lblTip" runat="server" ForeColor="Red"></asp:Label>
        </div>
    </form>
</body>
</html>