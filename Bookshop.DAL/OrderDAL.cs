using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Bookshop.Model;

namespace Bookshop.DAL
{
    public class OrderDAL
    {
        // 查询所有订单（含明细）
        public DataTable GetAllOrders()
        {
            string sql = "SELECT * FROM vw_OrderDetail ORDER BY OrderID DESC";
            return SQLHelper.ExecuteQuery(sql);
        }

        // 创建新订单
        public int AddOrder(int userId, decimal total)
        {
            string sql = @"INSERT INTO [Order](UserID, TotalAmount, Status)
                           VALUES(@UserID, @TotalAmount, N'未支付');
                           SELECT SCOPE_IDENTITY();";
            SqlParameter[] p =
            {
                new SqlParameter("@UserID", userId),
                new SqlParameter("@TotalAmount", total)
            };
            object result = SQLHelper.ExecuteScalar(sql, p);
            return Convert.ToInt32(result);
        }

        // 插入订单明细
        public void AddOrderItem(int orderId, int bookId, int quantity, decimal unitPrice)
        {
            string sql = @"INSERT INTO OrderItem (OrderID, BookID, Quantity, UnitPrice)
                           VALUES (@OrderID, @BookID, @Quantity, @UnitPrice)";
            SqlParameter[] p =
            {
                new SqlParameter("@OrderID", orderId),
                new SqlParameter("@BookID", bookId),
                new SqlParameter("@Quantity", quantity),
                new SqlParameter("@UnitPrice", unitPrice)
            };
            SQLHelper.ExecuteNonQuery(sql, p);
        }

        // 支付订单
        public void PayOrder(int orderId, decimal amount, string method)
        {
            string sql = @"INSERT INTO Payment (OrderID, Amount, PaymentMethod)
                           VALUES (@OrderID, @Amount, @Method)";
            SqlParameter[] p =
            {
                new SqlParameter("@OrderID", orderId),
                new SqlParameter("@Amount", amount),
                new SqlParameter("@Method", method)
            };
            SQLHelper.ExecuteNonQuery(sql, p);
        }

        // 删除订单（及明细）
        public void DeleteOrder(int orderId)
        {
            string sql = @"DELETE FROM Payment WHERE OrderID=@OrderID;
                           DELETE FROM OrderItem WHERE OrderID=@OrderID;
                           DELETE FROM [Order] WHERE OrderID=@OrderID;";
            SqlParameter p = new SqlParameter("@OrderID", orderId);
            SQLHelper.ExecuteNonQuery(sql, p);
        }
    }
}
