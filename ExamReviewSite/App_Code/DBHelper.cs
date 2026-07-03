using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

/// <summary>
/// 数据库访问帮助类，封装通用数据库操作
/// </summary>
public class DBHelper
{
    // 从Web.config读取连接字符串
    private static string connStr = ConfigurationManager.ConnectionStrings["ExamDB"].ConnectionString;

    /// <summary>
    /// 执行增删改操作，返回受影响行数
    /// </summary>
    public static int ExecuteNonQuery(string sql, params SqlParameter[] paras)
    {
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (paras != null && paras.Length > 0)
                {
                    foreach (SqlParameter p in paras)
                    {
                        cmd.Parameters.Add(new SqlParameter(p.ParameterName, p.Value));
                    }
                }
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
    /// <summary>
    /// 执行查询，返回SqlDataReader（使用完必须关闭）
    /// </summary>
    public static SqlDataReader ExecuteReader(string sql, params SqlParameter[] paras)
    {
        SqlConnection conn = new SqlConnection(connStr);
        using (SqlCommand cmd = new SqlCommand(sql, conn))
        {
            if (paras != null && paras.Length > 0)
            {
                foreach (SqlParameter p in paras)
                {
                    cmd.Parameters.Add(new SqlParameter(p.ParameterName, p.Value));
                }
            }
            conn.Open();
            return cmd.ExecuteReader(CommandBehavior.CloseConnection);
        }
    }
    /// <summary>
    /// 执行聚合查询，返回首行首列
    /// </summary>
    public static object ExecuteScalar(string sql, params SqlParameter[] paras)
    {
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (paras != null && paras.Length > 0)
                {
                    foreach (SqlParameter p in paras)
                    {
                        cmd.Parameters.Add(new SqlParameter(p.ParameterName, p.Value));
                    }
                }
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}