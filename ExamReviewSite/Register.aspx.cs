using System;
using System.Data.SqlClient;

public partial class Register : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // 页面生命周期：首次加载无需特殊处理
    }

    protected void btnRegister_Click(object sender, EventArgs e)
    {
        // 后台必须判断整体验证是否通过，防止绕过客户端验证
        if (!Page.IsValid)
            return;

        string name = txtUserName.Text.Trim();
        string pwd = txtPwd.Text.Trim();
        string phone = txtPhone.Text.Trim();

        // 参数化插入，防止SQL注入
        string sql = "INSERT INTO Users(UserName,UserPwd,Phone) VALUES(@name,@pwd,@phone)";
        SqlParameter[] paras = {
            new SqlParameter("@name", name),
            new SqlParameter("@pwd", pwd),
            new SqlParameter("@phone", phone)
        };

        try
        {
            int result = DBHelper.ExecuteNonQuery(sql, paras);
            if (result > 0)
            {
                Response.Write("<script>alert('注册成功，去登录');location.href='Login.aspx'</script>");
            }
            else
            {
                Response.Write("<script>alert('注册失败，请重试')</script>");
            }
        }
        catch
        {
            Response.Write("<script>alert('用户名已存在')</script>");
        }
    }
}