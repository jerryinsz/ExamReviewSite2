<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WrongBook.aspx.cs" Inherits="WrongBook" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="UTF-8">
    <title>我的错题本</title>
    <style>
        .container{width:900px;margin:30px auto;}
        .grid{width:100%;border-collapse:collapse;}
        .grid th,.grid td{border:1px solid #ccc;padding:8px;text-align:left;}
        .grid th{background:#f5f5f5;}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>我的错题本</h2>
            <a href="Default.aspx">返回首页</a>
            <hr />
            <asp:GridView ID="gvWrong" runat="server" AutoGenerateColumns="false" 
                CssClass="grid" OnRowCommand="gvWrong_RowCommand"
                DataKeyNames="WId">
                <Columns>
                    <asp:BoundField DataField="WId" HeaderText="编号" />
                    <asp:BoundField DataField="Subject" HeaderText="科目" />
                    <asp:BoundField DataField="Question" HeaderText="题干" />
                    <asp:BoundField DataField="WrongTime" HeaderText="做错时间" DataFormatString="{0:yyyy-MM-dd}" />
                    <asp:TemplateField HeaderText="状态">
                        <ItemTemplate>
                            <%# Convert.ToBoolean(Eval("IsMastered")) ? "已掌握" : "未掌握" %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:ButtonField Text="标记掌握" CommandName="Master" />
                    <asp:ButtonField Text="删除" CommandName="Delete" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>