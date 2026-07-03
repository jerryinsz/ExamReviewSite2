<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Quiz.aspx.cs" Inherits="Quiz" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="UTF-8">
    <title>在线答题</title>
    <style>
        .quiz-box{width:700px;margin:50px auto;}
        .question{font-size:18px;margin:20px 0;}
        .option{margin:10px 0;padding:10px;border:1px solid #eee;border-radius:4px;}
        .nav-btn{margin-top:30px;text-align:center;}
        .result{padding:15px;background:#f5f5f5;margin:10px 0;}
        .correct{color:green;}
        .wrong{color:red;}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="quiz-box">
            <h2>在线答题 <span style="font-size:14px;color:#666">第 <asp:Label ID="lblIndex" runat="server"></asp:Label> / <asp:Label ID="lblTotal" runat="server"></asp:Label> 题</span></h2>
            
            <div class="question">
                <asp:Literal ID="ltQuestion" runat="server"></asp:Literal>
            </div>

            <div id="optionsArea" runat="server">
                <asp:RadioButtonList ID="rblOptions" runat="server"></asp:RadioButtonList>
            </div>

            <div class="result" id="divResult" runat="server" visible="false">
                <p>你的答案：<span class="wrong"><asp:Literal ID="ltUserAns" runat="server"></asp:Literal></span></p>
                <p>正确答案：<span class="correct"><asp:Literal ID="ltRightAns" runat="server"></asp:Literal></span></p>
                <p>解析：<asp:Literal ID="ltAnalysis" runat="server"></asp:Literal></p>
            </div>

            <div class="nav-btn">
                <asp:Button ID="btnPrev" runat="server" Text="上一题" OnClick="btnPrev_Click" Visible="false" />
                <asp:Button ID="btnNext" runat="server" Text="下一题" OnClick="btnNext_Click" />
                <asp:Button ID="btnSubmit" runat="server" Text="提交答卷" OnClick="btnSubmit_Click" Visible="false" />
            </div>
        </div>
    </form>
</body>
</html>