using System;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class ArticleDetail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            int id;
            if (!int.TryParse(Request.QueryString["id"], out id))
            {
                Response.Redirect("ArticleList.aspx");
                return;
            }

            // 查询详情
            string sql = "SELECT Title,Content,Subject FROM Articles WHERE ArticleId=@id";
            SqlParameter para = new SqlParameter("@id", id);
            SqlDataReader dr = DBHelper.ExecuteReader(sql, para);
            if (dr.Read())
            {
                ltTitle.Text = dr["Title"].ToString();
                // 输出HTML内容
                ltContent.Text = dr["Content"].ToString();
                string subject = dr["Subject"].ToString();
                dr.Close();

                // 上一篇
                string prevSql = "SELECT TOP 1 ArticleId,Title FROM Articles WHERE ArticleId<@id AND Subject=@subject ORDER BY ArticleId DESC";
                SqlParameter[] prevParas = {
                    new SqlParameter("@id", id),
                    new SqlParameter("@subject", subject)
                };
                object prevId = DBHelper.ExecuteScalar(prevSql, prevParas);
                if (prevId != null)
                {
                    hlPrev.NavigateUrl = "ArticleDetail.aspx?id=" + prevId;
                    hlPrev.Visible = true;
                }

                // 下一篇
                string nextSql = "SELECT TOP 1 ArticleId FROM Articles WHERE ArticleId>@id AND Subject=@subject ORDER BY ArticleId ASC";
                object nextId = DBHelper.ExecuteScalar(nextSql, prevParas);
                if (nextId != null)
                {
                    hlNext.NavigateUrl = "ArticleDetail.aspx?id=" + nextId;
                    hlNext.Visible = true;
                }
            }
            else
            {
                dr.Close();
                Response.Redirect("ArticleList.aspx");
            }
        }
    }
}