using System;
using System.Windows.Forms;
using Bookshop.BLL;

namespace Bookshop.UI
{
    public partial class OrderControl : UserControl
    {
        private readonly OrderBLL bll = new OrderBLL();

        public OrderControl()
        {
            InitializeComponent();
        }

        private void OrderControl_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            dgvOrders.DataSource = null;
            dgvOrders.DataSource = bll.GetOrders();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string uidStr = Microsoft.VisualBasic.Interaction.InputBox("输入用户ID（默认1）:", "新建订单", "1");
            string bidStr = Microsoft.VisualBasic.Interaction.InputBox("输入图书ID:", "新建订单");
            string qtyStr = Microsoft.VisualBasic.Interaction.InputBox("输入数量:", "新建订单");
            string priceStr = Microsoft.VisualBasic.Interaction.InputBox("输入单价:", "新建订单");

            if (int.TryParse(uidStr, out int uid) && int.TryParse(bidStr, out int bid)
                && int.TryParse(qtyStr, out int qty) && decimal.TryParse(priceStr, out decimal price))
            {
                int orderId = bll.CreateOrder(uid, bid, qty, price);
                MessageBox.Show($"创建成功！订单号：{orderId}");
                LoadOrders();
            }
            else
            {
                MessageBox.Show("输入格式错误！");
            }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0) return;

            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["OrderID"].Value);
            string amountStr = Microsoft.VisualBasic.Interaction.InputBox("输入支付金额:", "支付订单");
            string method = Microsoft.VisualBasic.Interaction.InputBox("输入支付方式（支付宝/微信）:", "支付订单");

            if (decimal.TryParse(amountStr, out decimal amount))
            {
                bll.Pay(orderId, amount, method);
                MessageBox.Show("支付成功！（状态自动更新）");
                LoadOrders();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0) return;
            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["OrderID"].Value);

            if (MessageBox.Show("确定删除该订单？", "确认", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                bll.Delete(orderId);
                MessageBox.Show("删除成功！");
                LoadOrders();
            }
        }
    }
}
