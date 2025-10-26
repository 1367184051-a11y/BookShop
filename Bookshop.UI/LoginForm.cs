// LoginForm.cs
using System;
using System.Drawing;
using System.Windows.Forms;
using Bookshop.BLL;
using Bookshop.Model;

namespace Bookshop.UI
{
    public partial class LoginForm : Form
    {
        private readonly UserBLL userBLL = new UserBLL();
        private bool isAdminLogin = false; // 标记当前是否为管理员登录模式

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
            this.AcceptButton = btnLogin;
            this.CancelButton = btnExit;

            // 初始隐藏管理员区域
            ToggleAdminLogin(false);
        }

        // 切换管理员登录区域显示
        private void ToggleAdminLogin(bool show)
        {
            lblAdminPassword.Visible = show;
            txtAdminPassword.Visible = show;
            lblSwitchMode.Text = show ? "← 切换到顾客登录" : "管理员登录 →";
            isAdminLogin = show;

            // 清空输入
            if (!show)
            {
                txtAdminPassword.Text = "";
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (isAdminLogin)
            {
                // 管理员登录
                string password = txtAdminPassword.Text.Trim();
                if (string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("请输入管理员密码！");
                    return;
                }

                // 这里可以使用静态密码或从配置中读取
                // 为了安全，建议使用数据库中的管理员账户
                User user = userBLL.Login("admin", password);
                if (user != null && user.Role == "Admin")
                {
                    MessageBox.Show($"欢迎管理员 {user.UserName}", "登录成功");
                    this.Hide();
                    MainForm main = new MainForm(user);
                    main.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("管理员密码错误！", "登录失败");
                }
            }
            else
            {
                // 顾客登录
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text.Trim();

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("请输入用户名和密码！");
                    return;
                }

                User user = userBLL.Login(username, password);
                if (user != null)
                {
                    string welcomeMsg = user.Role == "Admin" ?
                        $"欢迎管理员 {user.UserName}" :
                        $"欢迎 {user.UserName}（角色：{user.Role}）";

                    MessageBox.Show(welcomeMsg, "登录成功");
                    this.Hide();
                    MainForm main = new MainForm(user);
                    main.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("用户名或密码错误！", "登录失败");
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // 切换登录模式
        private void lblSwitchMode_Click(object sender, EventArgs e)
        {
            ToggleAdminLogin(!isAdminLogin);
        }
    }
}