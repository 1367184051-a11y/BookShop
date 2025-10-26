using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bookshop.BLL;
using Bookshop.Model;

namespace Bookshop.UI
{
    public partial class UserManagementControl : UserControl
    {
        private UserBLL userBLL = new UserBLL();
        private DataTable usersData;
        private int currentEditUserId = -1;

        public UserManagementControl()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            usersData = userBLL.GetAllUsers();
            dgvUsers.DataSource = usersData;
            FormatDataGridView();
        }

        private void FormatDataGridView()
        {
            if (dgvUsers.Columns.Count > 0)
            {
                dgvUsers.Columns["UserID"].HeaderText = "用户ID";
                dgvUsers.Columns["UserName"].HeaderText = "用户名";
                dgvUsers.Columns["RealName"].HeaderText = "真实姓名";
                dgvUsers.Columns["Email"].HeaderText = "邮箱";
                dgvUsers.Columns["Phone"].HeaderText = "电话";
                dgvUsers.Columns["Address"].HeaderText = "地址";
                dgvUsers.Columns["Role"].HeaderText = "角色";
                dgvUsers.Columns["IsActive"].HeaderText = "状态";
                dgvUsers.Columns["CreatedAt"].HeaderText = "创建时间";

                // 格式化状态列
                if (dgvUsers.Columns["IsActive"] != null)
                {
                    dgvUsers.Columns["IsActive"].DefaultCellStyle.NullValue = "激活";
                    dgvUsers.Columns["IsActive"].DefaultCellStyle.Format = "激活;禁用";
                }
            }
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvUsers.SelectedRows[0];
                currentEditUserId = Convert.ToInt32(row.Cells["UserID"].Value);

                txtUserName.Text = row.Cells["UserName"].Value.ToString();
                txtRealName.Text = row.Cells["RealName"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
                cmbRole.Text = row.Cells["Role"].Value.ToString();
                chkIsActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                MessageBox.Show("请输入用户名！");
                return;
            }

            if (userBLL.IsUserNameExists(txtUserName.Text))
            {
                MessageBox.Show("用户名已存在！");
                return;
            }

            User newUser = new User
            {
                UserName = txtUserName.Text.Trim(),
                RealName = txtRealName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Role = cmbRole.SelectedItem.ToString(),
                IsActive = chkIsActive.Checked
            };

            // 默认密码为123456
            if (userBLL.AddUser(newUser, "123456"))
            {
                MessageBox.Show("用户添加成功！初始密码：123456");
                LoadUsers();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("用户添加失败！");
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (currentEditUserId <= 0)
            {
                MessageBox.Show("请选择要修改的用户！");
                return;
            }

            User user = userBLL.GetUserById(currentEditUserId);
            if (user != null)
            {
                user.UserName = txtUserName.Text.Trim();
                user.RealName = txtRealName.Text.Trim();
                user.Email = txtEmail.Text.Trim();
                user.Phone = txtPhone.Text.Trim();
                user.Address = txtAddress.Text.Trim();
                user.Role = cmbRole.SelectedItem.ToString();
                user.IsActive = chkIsActive.Checked;

                if (userBLL.UpdateUser(user))
                {
                    MessageBox.Show("用户信息更新成功！");
                    LoadUsers();
                }
                else
                {
                    MessageBox.Show("用户信息更新失败！");
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentEditUserId <= 0)
            {
                MessageBox.Show("请选择要删除的用户！");
                return;
            }

            if (MessageBox.Show("确定要删除这个用户吗？", "确认删除",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (userBLL.DeleteUser(currentEditUserId))
                {
                    MessageBox.Show("用户删除成功！");
                    LoadUsers();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("用户删除失败！");
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (currentEditUserId <= 0)
            {
                MessageBox.Show("请选择要重置密码的用户！");
                return;
            }

            string newPassword = "123456"; // 重置为默认密码
            if (userBLL.ResetPassword(currentEditUserId, newPassword))
            {
                MessageBox.Show($"密码重置成功！新密码：{newPassword}");
            }
            else
            {
                MessageBox.Show("密码重置失败！");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void ClearInputs()
        {
            currentEditUserId = -1;
            txtUserName.Text = "";
            txtRealName.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            cmbRole.SelectedIndex = 0;
            chkIsActive.Checked = true;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (usersData != null)
            {
                string searchText = txtSearch.Text.Trim().ToLower();
                if (string.IsNullOrEmpty(searchText))
                {
                    dgvUsers.DataSource = usersData;
                }
                else
                {
                    DataView dv = usersData.DefaultView;
                    dv.RowFilter = $"UserName LIKE '%{searchText}%' OR RealName LIKE '%{searchText}%' OR Email LIKE '%{searchText}%'";
                    dgvUsers.DataSource = dv;
                }
            }
        }
    }
}