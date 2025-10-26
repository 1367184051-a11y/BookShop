// Bookshop.DAL/UserDAL.cs
using System;
using System.Data;
using System.Data.SqlClient;
using Bookshop.Model;

namespace Bookshop.DAL
{
    public class UserDAL
    {
        // 登录查询
        private const string SQL_Login = "SELECT TOP 1 * FROM [User] WHERE UserName=@UserName AND PasswordHash=@PasswordHash AND IsActive=1";

        // 用户管理相关SQL
        private const string SQL_GetAllUsers = "SELECT * FROM [User] ORDER BY CreatedAt DESC";
        private const string SQL_GetUserById = "SELECT * FROM [User] WHERE UserID=@UserID";
        private const string SQL_InsertUser = @"INSERT INTO [User] (UserName, PasswordHash, Email, Role, RealName, Phone, Address, IsActive) 
                                              VALUES (@UserName, @PasswordHash, @Email, @Role, @RealName, @Phone, @Address, @IsActive); SELECT SCOPE_IDENTITY();";
        private const string SQL_UpdateUser = @"UPDATE [User] SET UserName=@UserName, Email=@Email, Role=@Role, RealName=@RealName, 
                                              Phone=@Phone, Address=@Address, IsActive=@IsActive WHERE UserID=@UserID";
        private const string SQL_DeleteUser = "DELETE FROM [User] WHERE UserID=@UserID";
        private const string SQL_UpdatePassword = "UPDATE [User] SET PasswordHash=@PasswordHash WHERE UserID=@UserID";

        public User GetUserByLogin(string userName, string passwordHash)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@UserName", SqlDbType.NVarChar) { Value = userName },
                new SqlParameter("@PasswordHash", SqlDbType.NVarChar) { Value = passwordHash }
            };

            DataTable dt = SQLHelper.ExecuteQuery(SQL_Login, p);
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new User
            {
                UserID = Convert.ToInt32(r["UserID"]),
                UserName = r["UserName"].ToString(),
                PasswordHash = r["PasswordHash"].ToString(),
                Email = r["Email"] == DBNull.Value ? "" : r["Email"].ToString(),
                Role = r["Role"] == DBNull.Value ? "Customer" : r["Role"].ToString(),
                RealName = r["RealName"] == DBNull.Value ? "" : r["RealName"].ToString(),
                Phone = r["Phone"] == DBNull.Value ? "" : r["Phone"].ToString(),
                Address = r["Address"] == DBNull.Value ? "" : r["Address"].ToString(),
                IsActive = Convert.ToBoolean(r["IsActive"]),
                CreatedAt = Convert.ToDateTime(r["CreatedAt"])
            };
        }

        // 获取所有用户
        public DataTable GetAllUsers()
        {
            return SQLHelper.ExecuteQuery(SQL_GetAllUsers);
        }

        // 根据ID获取用户
        public User GetUserById(int userId)
        {
            SqlParameter[] p = { new SqlParameter("@UserID", SqlDbType.Int) { Value = userId } };
            DataTable dt = SQLHelper.ExecuteQuery(SQL_GetUserById, p);

            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new User
            {
                UserID = Convert.ToInt32(r["UserID"]),
                UserName = r["UserName"].ToString(),
                PasswordHash = r["PasswordHash"].ToString(),
                Email = r["Email"] == DBNull.Value ? "" : r["Email"].ToString(),
                Role = r["Role"] == DBNull.Value ? "Customer" : r["Role"].ToString(),
                RealName = r["RealName"] == DBNull.Value ? "" : r["RealName"].ToString(),
                Phone = r["Phone"] == DBNull.Value ? "" : r["Phone"].ToString(),
                Address = r["Address"] == DBNull.Value ? "" : r["Address"].ToString(),
                IsActive = Convert.ToBoolean(r["IsActive"]),
                CreatedAt = Convert.ToDateTime(r["CreatedAt"])
            };
        }

        // 添加用户
        public int AddUser(User user)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@UserName", SqlDbType.NVarChar) { Value = user.UserName },
                new SqlParameter("@PasswordHash", SqlDbType.NVarChar) { Value = user.PasswordHash },
                new SqlParameter("@Email", SqlDbType.NVarChar) { Value = (object)user.Email ?? DBNull.Value },
                new SqlParameter("@Role", SqlDbType.NVarChar) { Value = user.Role },
                new SqlParameter("@RealName", SqlDbType.NVarChar) { Value = (object)user.RealName ?? DBNull.Value },
                new SqlParameter("@Phone", SqlDbType.NVarChar) { Value = (object)user.Phone ?? DBNull.Value },
                new SqlParameter("@Address", SqlDbType.NVarChar) { Value = (object)user.Address ?? DBNull.Value },
                new SqlParameter("@IsActive", SqlDbType.Bit) { Value = user.IsActive }
            };

            object result = SQLHelper.ExecuteScalar(SQL_InsertUser, p);
            return Convert.ToInt32(result);
        }

        // 更新用户
        public bool UpdateUser(User user)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@UserID", SqlDbType.Int) { Value = user.UserID },
                new SqlParameter("@UserName", SqlDbType.NVarChar) { Value = user.UserName },
                new SqlParameter("@Email", SqlDbType.NVarChar) { Value = (object)user.Email ?? DBNull.Value },
                new SqlParameter("@Role", SqlDbType.NVarChar) { Value = user.Role },
                new SqlParameter("@RealName", SqlDbType.NVarChar) { Value = (object)user.RealName ?? DBNull.Value },
                new SqlParameter("@Phone", SqlDbType.NVarChar) { Value = (object)user.Phone ?? DBNull.Value },
                new SqlParameter("@Address", SqlDbType.NVarChar) { Value = (object)user.Address ?? DBNull.Value },
                new SqlParameter("@IsActive", SqlDbType.Bit) { Value = user.IsActive }
            };

            return SQLHelper.ExecuteNonQuery(SQL_UpdateUser, p) > 0;
        }

        // 删除用户
        public bool DeleteUser(int userId)
        {
            SqlParameter[] p = { new SqlParameter("@UserID", SqlDbType.Int) { Value = userId } };
            return SQLHelper.ExecuteNonQuery(SQL_DeleteUser, p) > 0;
        }

        // 更新密码
        public bool UpdatePassword(int userId, string passwordHash)
        {
            SqlParameter[] p =
            {
                new SqlParameter("@UserID", SqlDbType.Int) { Value = userId },
                new SqlParameter("@PasswordHash", SqlDbType.NVarChar) { Value = passwordHash }
            };
            return SQLHelper.ExecuteNonQuery(SQL_UpdatePassword, p) > 0;
        }
    }
}