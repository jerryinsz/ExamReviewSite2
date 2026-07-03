using System;
using System.Data.SqlClient;

public partial class WrongBook : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }
            BindWrongList();
        }
    }

    private void BindWrongList()
    {
        int userId = Convert.ToInt32(Session["UserId"]);
        // 多表联查：错题表关联题库表
        string sql = @"
            SELECT w.WId,q.Subject,q.Question,w.WrongTime,w.IsMastered
            FROM WrongQuestions w
            INNER JOIN Questions q ON w.QId=q.QId
            WHERE w.UserId=@uid
            ORDER BY w.WrongTime DESC
        ";
        SqlParameter para = new SqlParameter("@uid", userId);

        SqlDataReader dr = DBHelper.ExecuteReader(sql, para);
        gvWrong.DataSource = dr;
        gvWrong.DataBind();
        dr.Close();
    }

    protected void gvWrong_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        int wid = Convert.ToInt32(e.CommandArgument);

        if (e.CommandName == "Master")
        {
            // 标记已掌握
            string sql = "UPDATE WrongQuestions SET IsMastered=1 WHERE WId=@wid";
            SqlParameter para = new SqlParameter("@wid", wid);
            DBHelper.ExecuteNonQuery(sql, para);
        }
        else if (e.CommandName == "Delete")
        {
            // 删除错题
            string sql = "DELETE FROM WrongQuestions WHERE WId=@wid";
            SqlParameter para = new SqlParameter("@wid", wid);
            DBHelper.ExecuteNonQuery(sql, para);
        }

        BindWrongList();
    }
}