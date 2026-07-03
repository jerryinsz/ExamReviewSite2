using System;
using System.Data.SqlClient;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // 1. 访问量统计 - Application全局对象
            Application.Lock();
            if (Application["VisitCount"] == null)
                Application["VisitCount"] = 1;
            else
                Application["VisitCount"] = Convert.ToInt32(Application["VisitCount"]) + 1;
            Application.UnLock();
            lblCount.Text = Application["VisitCount"].ToString();

            // 2. 登录状态判断 - Session
            if (Session["UserName"] != null)
            {
                ltUser.Text = "欢迎，" + Session["UserName"].ToString() + " &nbsp;&nbsp;";
                lbLogout.Visible = true;
            }
            else
            {
                ltUser.Text = "<a href='Login.aspx'>请登录</a> &nbsp;&nbsp;";
            }

            // 3. 绑定科目统计数据 - Repeater数据绑定
            BindSubjectData();
        }
    }

    private void BindSubjectData()
    {
        // 分组统计每个科目的资料数和题目数
        string sql = @"
            SELECT s.Subject,
                ISNULL(a.ArticleCount,0) as ArticleCount,
                ISNULL(q.QCount,0) as QCount
            FROM (
                SELECT DISTINCT Subject FROM Articles
                UNION
                SELECT DISTINCT Subject FROM Questions
            ) s
            LEFT JOIN (SELECT Subject,COUNT(*) ArticleCount FROM Articles GROUP BY Subject) a ON s.Subject=a.Subject
            LEFT JOIN (SELECT Subject,COUNT(*) QCount FROM Questions GROUP BY Subject) q ON s.Subject=q.Subject
        ";

        SqlDataReader dr = DBHelper.ExecuteReader(sql);
        rptSubject.DataSource = dr;
        rptSubject.DataBind();
        dr.Close();
    }

    protected void lbLogout_Click(object sender, EventArgs e)
    {
        // 销毁会话，跳转登录页
        Session.Abandon();
        Response.Redirect("Login.aspx");
    }
}