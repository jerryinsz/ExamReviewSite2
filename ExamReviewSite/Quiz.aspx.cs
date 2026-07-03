using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class Quiz : System.Web.UI.Page
{
    private List<int> QIdList
    {
        get
        {
            if (Session["QIdList"] == null)
                Session["QIdList"] = new List<int>();
            return (List<int>)Session["QIdList"];
        }
        set { Session["QIdList"] = value; }
    }

    private int CurrentIndex
    {
        get { return Convert.ToInt32(Session["CurrentIndex"]); }
        set { Session["CurrentIndex"] = value; }
    }

    private string[] UserAnswers
    {
        get { return (string[])Session["UserAnswers"]; }
        set { Session["UserAnswers"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            // 首次加载：随机抽取题目
            InitQuestions();
            LoadQuestion();
        }
    }

    private void InitQuestions()
    {
        string subject = Session["QuizSubject"].ToString();
        string type = Session["QuizType"].ToString();
        int count = Convert.ToInt32(Session["QuizCount"]);

        // 随机抽取指定数量的题目
        string sql = string.Format(
            "SELECT TOP {0} QId FROM Questions WHERE Subject=@subject AND QType=@type ORDER BY NEWID()",
            count
        );
        SqlParameter[] paras = {
            new SqlParameter("@subject", subject),
            new SqlParameter("@type", type)
        };

        List<int> ids = new List<int>();
        SqlDataReader dr = DBHelper.ExecuteReader(sql, paras);
        while (dr.Read())
        {
            ids.Add(Convert.ToInt32(dr["QId"]));
        }
        dr.Close();

        QIdList = ids;
        lblTotal.Text = count.ToString();
    }

    private void LoadQuestion()
    {
        int qId = QIdList[CurrentIndex];
        lblIndex.Text = (CurrentIndex + 1).ToString();

        string sql = "SELECT * FROM Questions WHERE QId=@qid";
        SqlParameter para = new SqlParameter("@qid", qId);
        SqlDataReader dr = DBHelper.ExecuteReader(sql, para);
        if (dr.Read())
        {
            ltQuestion.Text = Server.HtmlEncode(dr["Question"].ToString());
            string qType = dr["QType"].ToString();

            // 绑定选项
            rblOptions.Items.Clear();
            if (qType == "single")
            {
                rblOptions.Items.Add(new ListItem("A. " + Server.HtmlEncode(dr["OptionA"].ToString()), "A"));
                rblOptions.Items.Add(new ListItem("B. " + Server.HtmlEncode(dr["OptionB"].ToString()), "B"));
                rblOptions.Items.Add(new ListItem("C. " + Server.HtmlEncode(dr["OptionC"].ToString()), "C"));
                rblOptions.Items.Add(new ListItem("D. " + Server.HtmlEncode(dr["OptionD"].ToString()), "D"));
            }
            else
            {
                rblOptions.Items.Add(new ListItem("正确", "T"));
                rblOptions.Items.Add(new ListItem("错误", "F"));
            }

            // 回显已选答案
            if (UserAnswers[CurrentIndex] != null)
                rblOptions.SelectedValue = UserAnswers[CurrentIndex];

            dr.Close();
        }
        else
        {
            dr.Close();
        }

        // 按钮显示控制
        btnPrev.Visible = CurrentIndex > 0;
        btnNext.Visible = CurrentIndex < QIdList.Count - 1;
        btnSubmit.Visible = CurrentIndex == QIdList.Count - 1;
    }

    private void SaveCurrentAnswer()
    {
        if (!string.IsNullOrEmpty(rblOptions.SelectedValue))
        {
            UserAnswers[CurrentIndex] = rblOptions.SelectedValue;
        }
    }

    protected void btnPrev_Click(object sender, EventArgs e)
    {
        SaveCurrentAnswer();
        CurrentIndex--;
        LoadQuestion();
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        SaveCurrentAnswer();
        CurrentIndex++;
        LoadQuestion();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        SaveCurrentAnswer();
        int rightCount = 0;
        int userId = Convert.ToInt32(Session["UserId"]);

        // 判分 + 错题入库
        for (int i = 0; i < QIdList.Count; i++)
        {
            string sql = "SELECT Answer FROM Questions WHERE QId=@qid";
            SqlParameter para = new SqlParameter("@qid", QIdList[i]);
            string rightAns = DBHelper.ExecuteScalar(sql, para).ToString();

            if (UserAnswers[i] == rightAns)
            {
                rightCount++;
            }
            else
            {
                // 错题写入错题本，先判断是否已存在
                string checkSql = "SELECT WId FROM WrongQuestions WHERE UserId=@uid AND QId=@qid";
                SqlParameter[] checkParas = {
                    new SqlParameter("@uid", userId),
                    new SqlParameter("@qid", QIdList[i])
                };
                if (DBHelper.ExecuteScalar(checkSql, checkParas) == null)
                {
                    string insertSql = "INSERT INTO WrongQuestions(UserId,QId) VALUES(@uid,@qid)";
                    DBHelper.ExecuteNonQuery(insertSql, checkParas);
                }
            }
        }

        // 显示结果
        double rate = (double)rightCount / QIdList.Count * 100;
        Response.Write(string.Format(
            "<script>alert('答题完成！答对{0}题，正确率{1:F1}%');location.href='WrongBook.aspx'</script>",
            rightCount, rate
        ));
    }
}