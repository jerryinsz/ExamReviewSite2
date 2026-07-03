using System;
using System.Data;
using System.Data.SqlClient;

public partial class QuizSelect : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // 未登录跳转登录页
            if (Session["UserId"] == null)
            {
                Response.Write("<script>alert('请先登录');location.href='Login.aspx'</script>");
                return;
            }
            // 初始化题目数量下拉框
            BindCountOptions();
        }
    }

    private void BindCountOptions()
    {
        // 查询当前科目对应题型的总题数
        string sql = "SELECT COUNT(*) FROM Questions WHERE Subject=@subject AND QType=@type";
        SqlParameter[] paras = {
            new SqlParameter("@subject", ddlSubject.SelectedValue),
            new SqlParameter("@type", ddlType.SelectedValue)
        };
        int total = Convert.ToInt32(DBHelper.ExecuteScalar(sql, paras));

        ddlCount.Items.Clear();
        for (int i = 1; i <= total; i++)
        {
            ddlCount.Items.Add(i.ToString());
        }
    }

    protected void ddlSubject_SelectedIndexChanged(object sender, EventArgs e)
    {
        // 科目切换时更新可选题目数量
        BindCountOptions();
    }

    protected void btnStart_Click(object sender, EventArgs e)
    {
        // 将刷题配置存入Session，跳转到答题页
        Session["QuizSubject"] = ddlSubject.SelectedValue;
        Session["QuizType"] = ddlType.SelectedValue;
        Session["QuizCount"] = int.Parse(ddlCount.SelectedValue);
        Session["CurrentIndex"] = 0; // 当前题号
        Session["UserAnswers"] = new string[int.Parse(ddlCount.SelectedValue)]; // 用户答案数组

        Response.Redirect("Quiz.aspx");
    }
}