// Bookshop.BLL/UserBLL.cs
using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using Bookshop.DAL;
using Bookshop.Model;

namespace Bookshop.BLL
{
    public class UserBLL
    {
        private readonly UserDAL userDal = new UserDAL();

        // 登录方法
        public User Login(string username, string plainPassword)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(plainPassword))
                return null;

            string hash = ComputeSHA256(plainPassword);
            return userDal.GetUserByLogin(username, hash);
        }

        // SHA256加密
        public static string ComputeSHA256(string input)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        // 用户管理方法
        public DataTable GetAllUsers()
        {
            return userDal.GetAllUsers();
        }

        public User GetUserById(int userId)
        {
            return userDal.GetUserById(userId);
        }

        public bool AddUser(User user, string password)
        {
            if (string.IsNullOrWhiteSpace(user.UserName) || string.IsNullOrWhiteSpace(password))
                return false;

            user.PasswordHash = ComputeSHA256(password);
            return userDal.AddUser(user) > 0;
        }

        public bool UpdateUser(User user)
        {
            return userDal.UpdateUser(user);
        }

        public bool DeleteUser(int userId)
        {
            return userDal.DeleteUser(userId);
        }

        public bool ResetPassword(int userId, string newPassword)
        {
            string hash = ComputeSHA256(newPassword);
            return userDal.UpdatePassword(userId, hash);
        }

        // 验证用户名是否已存在
        public bool IsUserNameExists(string userName)
        {
            var users = userDal.GetAllUsers();
            foreach (DataRow row in users.Rows)
            {
                if (row["UserName"].ToString().Equals(userName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }
}