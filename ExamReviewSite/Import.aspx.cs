using System;
using System.Data.SqlClient;
using System.IO;
using System.Text;

public partial class Import : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // 权限控制：未登录跳转登录页
        if (Session["UserId"] == null)
        {
            Response.Redirect("Login.aspx");
        }
    }

    // ========== 导入题库 ==========
    protected void btnImportQ_Click(object sender, EventArgs e)
    {
        if (!fuQuestion.HasFile)
        {
            ShowError("请先选择要导入的题库文件");
            return;
        }

        string ext = Path.GetExtension(fuQuestion.FileName).ToLower();
        if (ext != ".txt" && ext != ".csv")
        {
            ShowError("只支持 .txt 或 .csv 文件");
            return;
        }

        int successCount = 0;
        int failCount = 0;

        // 读取上传的文件流，默认 UTF-8 编码
        using (StreamReader sr = new StreamReader(fuQuestion.FileContent, Encoding.UTF8))
        {
            string line;
            // 逐行读取
            while ((line = sr.ReadLine()) != null)
            {
                // 跳过空行
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // 按制表符 \t 拆分字段，避免题干里的逗号干扰
                string[] fields = line.Split('\t');

                // 字段数不足则跳过
                if (fields.Length < 6)
                {
                    failCount++;
                    continue;
                }

                try
                {
                    string subject = fields[0].Trim();
                    string qType = fields[1].Trim();
                    string question = fields[2].Trim();
                    string optionA = fields.Length > 3 ? fields[3].Trim() : "";
                    string optionB = fields.Length > 4 ? fields[4].Trim() : "";
                    string optionC = fields.Length > 5 ? fields[5].Trim() : "";
                    string optionD = fields.Length > 6 ? fields[6].Trim() : "";
                    string answer = fields.Length > 7 ? fields[7].Trim() : "";
                    string analysis = fields.Length > 8 ? fields[8].Trim() : "";

                    // 参数化插入
                    string sql = @"
                        INSERT INTO Questions(Subject,QType,Question,OptionA,OptionB,OptionC,OptionD,Answer,Analysis)
                        VALUES(@subject,@qtype,@question,@a,@b,@c,@d,@answer,@analysis)
                    ";
                    SqlParameter[] paras = {
                        new SqlParameter("@subject", subject),
                        new SqlParameter("@qtype", qType),
                        new SqlParameter("@question", question),
                        new SqlParameter("@a", optionA),
                        new SqlParameter("@b", optionB),
                        new SqlParameter("@c", optionC),
                        new SqlParameter("@d", optionD),
                        new SqlParameter("@answer", answer),
                        new SqlParameter("@analysis", analysis)
                    };

                    DBHelper.ExecuteNonQuery(sql, paras);
                    successCount++;
                }
                catch
                {
                    failCount++;
                }
            }
        }

        ShowResult(string.Format("题库导入完成！成功 {0} 条，失败 {1} 条", successCount, failCount));
    }

    // ========== 导入复习资料 ==========
    protected void btnImportA_Click(object sender, EventArgs e)
    {
        if (!fuArticle.HasFile)
        {
            ShowError("请先选择要导入的资料文件");
            return;
        }

        string ext = Path.GetExtension(fuArticle.FileName).ToLower();
        if (ext != ".txt" && ext != ".csv")
        {
            ShowError("只支持 .txt 或 .csv 文件");
            return;
        }

        int successCount = 0;
        int failCount = 0;

        using (StreamReader sr = new StreamReader(fuArticle.FileContent, Encoding.UTF8))
        {
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] fields = line.Split('\t');
                if (fields.Length < 3)
                {
                    failCount++;
                    continue;
                }

                try
                {
                    string subject = fields[0].Trim();
                    string title = fields[1].Trim();
                    string summary = fields[2].Trim();
                    string content = fields.Length > 3 ? fields[3].Trim() : "";

                    string sql = "INSERT INTO Articles(Subject,Title,Summary,Content) VALUES(@subject,@title,@summary,@content)";
                    SqlParameter[] paras = {
                        new SqlParameter("@subject", subject),
                        new SqlParameter("@title", title),
                        new SqlParameter("@summary", summary),
                        new SqlParameter("@content", content)
                    };

                    DBHelper.ExecuteNonQuery(sql, paras);
                    successCount++;
                }
                catch
                {
                    failCount++;
                }
            }
        }

        ShowResult(string.Format("资料导入完成！成功 {0} 条，失败 {1} 条", successCount, failCount));
    }

    // ========== 辅助方法 ==========
    private void ShowResult(string msg)
    {
        lblResult.Visible = true;
        lblResult.Text = msg;
        lblResult.CssClass = "result";
    }

    private void ShowError(string msg)
    {
        lblResult.Visible = true;
        lblResult.Text = msg;
        lblResult.CssClass = "result error";
    }
}