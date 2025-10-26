using Bookshop.Model;
using System;
using System.Data;
using System.Security.Policy;
using System.Windows.Forms;

namespace Bookshop.UI
{
    public partial class BookEditForm : Form
    {
        public Book BookData { get; private set; }
        private DataTable categories;
        private DataTable publishers;

        public BookEditForm(DataTable categories, DataTable publishers)
        {
            InitializeComponent();
            this.categories = categories;
            this.publishers = publishers;
            InitializeComboBoxes();
            BookData = new Book();
            BookData.IsActive = true;
            BookData.Language = "中文";
        }

        // 编辑构造 (传入 Book)
        public BookEditForm(DataTable categories, DataTable publishers, Book b) : this(categories, publishers)
        {
            BookData = b;
            LoadBookData();
        }

        private void InitializeComboBoxes()
        {
            // 初始化分类下拉框
            cbCategory.DataSource = categories;
            cbCategory.DisplayMember = "CategoryName";
            cbCategory.ValueMember = "CategoryID";

            // 初始化出版社下拉框
            cbPublisher.DataSource = publishers;
            cbPublisher.DisplayMember = "Name";
            cbPublisher.ValueMember = "PublisherID";

            // 初始化语言下拉框
            cbLanguage.Items.AddRange(new string[] { "中文", "英文", "日文", "其他" });
            if (cbLanguage.Items.Count > 0)
                cbLanguage.SelectedIndex = 0;
        }

        private void LoadBookData()
        {
            txtISBN.Text = BookData.ISBN;
            txtTitle.Text = BookData.Title;
            txtPrice.Text = BookData.Price.ToString("F2");
            numStock.Value = BookData.Stock;
            numPages.Value = BookData.Pages ?? 0;
            txtDescription.Text = BookData.Description;
            chkActive.Checked = BookData.IsActive;

            // 设置下拉框选中项
            if (BookData.PublishDate.HasValue)
            {
                dtPublishDate.Value = BookData.PublishDate.Value;
                dtPublishDate.Checked = true;
            }
            else
            {
                dtPublishDate.Checked = false;
            }

            // 设置语言
            if (!string.IsNullOrEmpty(BookData.Language))
                cbLanguage.Text = BookData.Language;

            // 设置分类和出版社
            if (BookData.CategoryID > 0)
            {
                foreach (DataRowView item in cbCategory.Items)
                {
                    if (Convert.ToInt32(item["CategoryID"]) == BookData.CategoryID)
                    {
                        cbCategory.SelectedItem = item;
                        break;
                    }
                }
            }

            if (BookData.PublisherID > 0)
            {
                foreach (DataRowView item in cbPublisher.Items)
                {
                    if (Convert.ToInt32(item["PublisherID"]) == BookData.PublisherID)
                    {
                        cbPublisher.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("书名不能为空");
                txtTitle.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtISBN.Text))
            {
                MessageBox.Show("ISBN不能为空");
                txtISBN.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("价格格式错误，必须为非负数");
                txtPrice.Focus();
                return;
            }

            if (cbCategory.SelectedItem == null)
            {
                MessageBox.Show("请选择分类");
                cbCategory.Focus();
                return;
            }

            if (cbPublisher.SelectedItem == null)
            {
                MessageBox.Show("请选择出版社");
                cbPublisher.Focus();
                return;
            }

            // 收集数据
            BookData.ISBN = txtISBN.Text.Trim();
            BookData.Title = txtTitle.Text.Trim();
            BookData.Price = price;
            BookData.Stock = (int)numStock.Value;
            BookData.Pages = numPages.Value > 0 ? (int)numPages.Value : (int?)null;
            BookData.Language = cbLanguage.Text;
            BookData.Description = txtDescription.Text.Trim();
            BookData.IsActive = chkActive.Checked;
            BookData.PublishDate = dtPublishDate.Checked ? dtPublishDate.Value : (DateTime?)null;

            // 设置分类和出版社的ID
            DataRowView selectedCategory = (DataRowView)cbCategory.SelectedItem;
            DataRowView selectedPublisher = (DataRowView)cbPublisher.SelectedItem;

            BookData.CategoryID = Convert.ToInt32(selectedCategory["CategoryID"]);
            BookData.PublisherID = Convert.ToInt32(selectedPublisher["PublisherID"]);

            // 设置显示名称
            BookData.CategoryName = selectedCategory["CategoryName"].ToString();
            BookData.PublisherName = selectedPublisher["Name"].ToString();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            // 只允许数字和小数点
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // 只允许一个小数点
            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }
    }
}