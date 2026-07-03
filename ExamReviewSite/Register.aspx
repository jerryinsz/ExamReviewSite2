<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Register.aspx.cs" Inherits="Register" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="UTF-8">
    <title>用户注册</title>
    <style>
        .form-box{width:400px;margin:50px auto;}
        .form-item{margin:10px 0;}
        .tip{color:red;margin-left:5px;}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="form-box">
            <h2 style="text-align:center">用户注册</h2>
            
            <div class="form-item">
                用户名：
                <asp:TextBox ID="txtUserName" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvName" runat="server" 
                    ControlToValidate="txtUserName" ErrorMessage="用户名不能为空"
                    Display="Dynamic" CssClass="tip"></asp:RequiredFieldValidator>
            </div>

            <div class="form-item">
                密&nbsp;&nbsp;&nbsp;码：
                <asp:TextBox ID="txtPwd" runat="server" TextMode="Password"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvPwd" runat="server" 
                    ControlToValidate="txtPwd" ErrorMessage="密码不能为空"
                    Display="Dynamic" CssClass="tip"></asp:RequiredFieldValidator>
            </div>

            <div class="form-item">
                确认密码：
                <asp:TextBox ID="txtRePwd" runat="server" TextMode="Password"></asp:TextBox>
                <asp:CompareValidator ID="cvPwd" runat="server" 
                    ControlToValidate="txtRePwd" ControlToCompare="txtPwd"
                    Operator="Equal" ErrorMessage="两次密码不一致"
                    Display="Dynamic" CssClass="tip"></asp:CompareValidator>
            </div>

            <div class="form-item">
                手机号：
                <asp:TextBox ID="txtPhone" runat="server"></asp:TextBox>
                <asp:RegularExpressionValidator ID="revPhone" runat="server" 
                    ControlToValidate="txtPhone" ValidationExpression="^1[3-9]\d{9}$"
                    ErrorMessage="手机号格式错误" Display="Dynamic" CssClass="tip"></asp:RegularExpressionValidator>
            </div>

            <div class="form-item" style="text-align:center">
                <asp:Button ID="btnRegister" runat="server" Text="注册" OnClick="btnRegister_Click" />
                <a href="Login.aspx">去登录</a>
            </div>

            <asp:ValidationSummary ID="vsAll" runat="server" ShowMessageBox="true" HeaderText="注册错误：" />
        </div>
    </form>
</body>
</html>