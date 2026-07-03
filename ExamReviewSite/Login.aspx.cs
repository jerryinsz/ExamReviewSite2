using System;
using System.Data.SqlClient;
using System.Web;

public partial class Login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // 首次加载读取Cookie，自动填充用户名
            if (Request.Cookies["UserName"] != null)
            {
                txtUserName.Text = Request.Cookies["UserName"].Value;
                chkRemember.Checked = true;
            }
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string name = txtUserName.Text.Trim();
        string pwd = txtPwd.Text.Trim();

        string sql = "SELECT UserId FROM Users WHERE UserName=@name AND UserPwd=@pwd";
        SqlParameter[] paras = {
            new SqlParameter("@name", name),
            new SqlParameter("@pwd", pwd)
        };

        object obj = DBHelper.ExecuteScalar(sql, paras);
        if (obj != null)
        {
            // 登录成功，保存Session
            Session["UserId"] = Convert.ToInt32(obj);
            Session["UserName"] = name;

            // 勾选记住密码则写入Cookie
            if (chkRemember.Checked)
            {
                HttpCookie cookie = new HttpCookie("UserName", name);
                cookie.Expires = DateTime.Now.AddDays(7);
                Response.Cookies.Add(cookie);
            }
            else
            {
                // 不勾选则清除Cookie
                HttpCookie cookie = new HttpCookie("UserName");
                cookie.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(cookie);
            }

            Response.Redirect("Default.aspx");
        }
        else
        {
            lblTip.Text = "账号或密码错误";
        }
    }
}