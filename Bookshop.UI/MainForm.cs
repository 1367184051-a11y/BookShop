using Bookshop.Model;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bookshop.UI
{
    public partial class MainForm : Form
    {
        private string currentUser;
        private User currentUserObj;
        private Button currentButton; // 用于高亮

        public MainForm(User user)
        {
            InitializeComponent();
            currentUserObj = user;
            currentUser = user.UserName;
            lblWelcome.Text = $"欢迎您，{currentUser} ({user.Role})";



            // 根据用户角色显示/隐藏功能
            if (user.Role != "Admin")
            {
                // 非管理员隐藏用户管理功能
                btnUserManagement.Visible = false;
                // 可以添加其他权限控制
            }

            StartWelcomeAnimation();

            // 设置窗体属性
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(900, 600);
        }
        // 保留原有构造函数以兼容旧代码
        public MainForm(string userName) : this(new User { UserName = userName, Role = "Customer" })
        {
        }
        private void StartWelcomeAnimation()
        {
            Timer timer = new Timer();
            int colorPhase = 0;

            timer.Interval = 120;
            timer.Tick += (s, e) =>
            {
                // 渐变颜色动画
                colorPhase = (colorPhase + 15) % 255;
                lblWelcome.ForeColor = Color.FromArgb(255, colorPhase, 255 - colorPhase);
            };
            timer.Start();
        }

        private void LoadModule(UserControl module, Button senderButton)
        {
            panelContent.Controls.Clear();
            module.Dock = DockStyle.Fill;
            panelContent.Controls.Add(module);
            HighlightButton(senderButton);
        }

        private void HighlightButton(Button btn)
        {
            if (currentButton != null)
            {
                currentButton.BackColor = Color.FromArgb(52, 73, 94);
            }

            currentButton = btn;
            btn.BackColor = Color.FromArgb(41, 128, 185);
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            LoadModule(new BookControl(), btnBook);
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            LoadModule(new OrderControl(), btnOrder);
        }
        private void btnUserManagement_Click(object sender, EventArgs e)
        {
            // 加载用户管理控件
            LoadModule(new UserManagementControl(), btnUserManagement);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("确定要退出登录吗？", "退出确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                this.Hide();
                LoginForm login = new LoginForm();
                login.Show();
            }
        }

        private void panelContent_Paint(object sender, PaintEventArgs e)
        {
            // 可选：添加一些绘制代码
            using (LinearGradientBrush brush = new LinearGradientBrush(
               panelContent.ClientRectangle,
               Color.FromArgb(240, 240, 240),
               Color.FromArgb(220, 220, 220),
               45F))
            {
                e.Graphics.FillRectangle(brush, panelContent.ClientRectangle);
            }
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            // 窗体大小变化时的处理
            // 由于使用了Dock布局，大部分控件会自动适应
            if (this.WindowState == FormWindowState.Maximized)
            {
                // 最大化时的特殊处理
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show("确定要退出系统吗？", "退出确认",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}