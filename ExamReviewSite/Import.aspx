<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Import.aspx.cs" Inherits="Import" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="UTF-8">
    <title>批量导入数据</title>
    <style>
        .box{width:600px;margin:50px auto;padding:30px;border:1px solid #eee;border-radius:8px;}
        .section{margin:25px 0;padding:15px;background:#f9f9f9;border-radius:5px;}
        .tip{color:#666;font-size:13px;margin:8px 0;}
        .result{margin-top:15px;padding:10px;background:#e8f5e9;color:#2e7d32;border-radius:4px;}
        .error{background:#ffebee;color:#c62828;}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="box">
            <h2 style="text-align:center">批量导入后台</h2>
            <p style="text-align:center;color:#999">仅管理员使用，导入前请先登录</p>

            <!-- 导入题库 -->
            <div class="section">
                <h3>一、批量导入题库</h3>
                <p class="tip">文件格式：txt / csv，制表符分隔，每行一道题</p>
                <p class="tip">字段顺序：科目 题型 题干 选项A 选项B 选项C 选项D 正确答案 解析</p>
                <asp:FileUpload ID="fuQuestion" runat="server" />
                <asp:Button ID="btnImportQ" runat="server" Text="导入题库" OnClick="btnImportQ_Click" />
            </div>

            <!-- 导入资料 -->
            <div class="section">
                <h3>二、批量导入复习资料</h3>
                <p class="tip">文件格式：txt / csv，制表符分隔，每行一篇资料</p>
                <p class="tip">字段顺序：科目 标题 摘要 正文内容</p>
                <asp:FileUpload ID="fuArticle" runat="server" />
                <asp:Button ID="btnImportA" runat="server" Text="导入资料" OnClick="btnImportA_Click" />
            </div>

            <div style="text-align:center">
                <a href="Default.aspx">返回首页</a>
            </div>

            <asp:Label ID="lblResult" runat="server" Visible="false"></asp:Label>
        </div>
    </form>
</body>
</html>