using System;
using System.Data.SqlClient;

public partial class ArticleList : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // 从URL获取科目参数
            string subject = Request.QueryString["subject"];
            ltTitle.Text = string.IsNullOrEmpty(subject) ? "全部" : subject;

            string sql = "SELECT ArticleId,Title,Summary,AddTime FROM Articles";
            if (!string.IsNullOrEmpty(subject))
            {
                sql += " WHERE Subject=@subject";
                SqlParameter para = new SqlParameter("@subject", subject);
                BindData(sql, para);
            }
            else
            {
                BindData(sql);
            }
        }
    }

    private void BindData(string sql, params SqlParameter[] paras)
    {
        SqlDataReader dr = DBHelper.ExecuteReader(sql, paras);
        rptList.DataSource = dr;
        rptList.DataBind();
        dr.Close();
    }
}