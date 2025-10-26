using System.Data;
using Bookshop.DAL;

namespace Bookshop.BLL
{
    public class OrderBLL
    {
        private readonly OrderDAL dal = new OrderDAL();

        public DataTable GetOrders()
        {
            return dal.GetAllOrders();
        }

        public int CreateOrder(int userId, int bookId, int qty, decimal price)
        {
            decimal total = qty * price;
            int orderId = dal.AddOrder(userId, total);
            dal.AddOrderItem(orderId, bookId, qty, price);
            return orderId;
        }

        public void Pay(int orderId, decimal amount, string method)
        {
            dal.PayOrder(orderId, amount, method);
        }

        public void Delete(int orderId)
        {
            dal.DeleteOrder(orderId);
        }
    }
}
