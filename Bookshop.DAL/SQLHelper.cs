// Bookshop.DAL/SQLHelper.cs
using System;
using System.Data;
using System.Data.SqlClient;

namespace Bookshop.DAL
{
    public static class SQLHelper
    {
        private static readonly string connStr = @"Data Source=LAPTOP-NPBEGLVN\SQLEXPRESS;Initial Catalog=BookshopDB;Integrated Security=True;";

        public static DataTable ExecuteDataTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // 为了兼容性，保留 ExecuteQuery 方法，但让它调用 ExecuteDataTable
        public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            return ExecuteDataTable(sql, parameters);
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}