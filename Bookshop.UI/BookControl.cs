using Bookshop.BLL;
using Bookshop.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Bookshop.UI
{
    public partial class BookControl : UserControl
    {
        private readonly BookBLL bll = new BookBLL();

        public BookControl()
        {
            InitializeComponent();
        }

        private void BookControl_Load(object sender, EventArgs e)
        {
            LoadCategoryComboFromDb();
            RefreshGrid();
            InitializePlaceholders();
        }

        private void InitializePlaceholders()
        {
            SetTextBoxPlaceholder(txtSearch, "搜索图书名称、作者或ISBN...");
            SetTextBoxPlaceholder(txtISBN, "ISBN号");
            SetTextBoxPlaceholder(txtTitle, "图书标题");
            SetTextBoxPlaceholder(txtPrice, "价格");
            SetTextBoxPlaceholder(txtCategory, "分类");
        }

        private void SetTextBoxPlaceholder(TextBox textBox, string placeholder)
        {
            textBox.Text = placeholder;
            textBox.ForeColor = Color.Gray;

            textBox.Enter += (s, e) =>
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = "";
                    textBox.ForeColor = SystemColors.WindowText;
                }
            };

            textBox.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }

        private string GetActualText(TextBox textBox, string placeholder)
        {
            return textBox.Text == placeholder ? "" : textBox.Text.Trim();
        }

        private void ClearPlaceholderState(TextBox textBox)
        {
            textBox.ForeColor = SystemColors.WindowText;
        }

        private void LoadCategoryComboFromDb()
        {
            try
            {
                var cats = bll.GetAllCategories();
                cbCategory.Items.Clear();
                cbCategory.Items.Add("");
                foreach (var c in cats) cbCategory.Items.Add(c);
                if (cbCategory.Items.Count > 0) cbCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载分类失败：" + ex.Message);
            }
        }

        private void RefreshGrid()
        {
            try
            {
                dgvBooks.DataSource = null;
                dgvBooks.DataSource = bll.GetAllBooks();
                FormatGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载图书失败：" + ex.Message);
            }
        }

        private void FormatGrid()
        {
            if (dgvBooks.Columns.Count > 0)
            {
                // 设置中文列名
                dgvBooks.Columns["ISBN"].HeaderText = "ISBN";
                dgvBooks.Columns["Title"].HeaderText = "书名";
                dgvBooks.Columns["Price"].HeaderText = "价格";
                dgvBooks.Columns["CategoryName"].HeaderText = "分类";
                dgvBooks.Columns["PublisherName"].HeaderText = "出版社";
                dgvBooks.Columns["PublishDate"].HeaderText = "出版日期";
                dgvBooks.Columns["Pages"].HeaderText = "页数";
                dgvBooks.Columns["Stock"].HeaderText = "库存";
                dgvBooks.Columns["Language"].HeaderText = "语言";
                dgvBooks.Columns["IsActive"].HeaderText = "是否上架";
                dgvBooks.Columns["Description"].HeaderText = "描述";

                // 设置列宽自适应
                dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // 设置日期格式
                dgvBooks.Columns["PublishDate"].DefaultCellStyle.Format = "yyyy-MM-dd";

                // 设置价格格式
                dgvBooks.Columns["Price"].DefaultCellStyle.Format = "C2";
                dgvBooks.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                // 隐藏ID列
                if (dgvBooks.Columns["BookID"] != null)
                    dgvBooks.Columns["BookID"].Visible = false;
                if (dgvBooks.Columns["PublisherID"] != null)
                    dgvBooks.Columns["PublisherID"].Visible = false;
                if (dgvBooks.Columns["CategoryID"] != null)
                    dgvBooks.Columns["CategoryID"].Visible = false;

                // 设置行高，让数据显示更清晰
                dgvBooks.RowTemplate.Height = 25;

                // 设置交替行颜色，提高可读性
                dgvBooks.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

                // 设置字体
                dgvBooks.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9F);
                dgvBooks.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string k = GetActualText(txtSearch, "搜索图书名称、作者或ISBN...");
                dgvBooks.DataSource = string.IsNullOrEmpty(k) ? bll.GetAllBooks() : bll.SearchBooks(k);
                FormatGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("查询失败：" + ex.Message);
            }
        }

        private void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string cat = cbCategory.SelectedItem == null ? "" : cbCategory.SelectedItem.ToString();
                dgvBooks.DataSource = string.IsNullOrEmpty(cat) ? bll.GetAllBooks() : bll.GetBooksByCategory(cat);
                FormatGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("按分类筛选失败：" + ex.Message);
            }
        }

        private Book GetSelectedBookFromGrid()
        {
            if (dgvBooks.CurrentRow == null) return null;
            return dgvBooks.CurrentRow.DataBoundItem as Book;
        }

        private void dgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            var b = GetSelectedBookFromGrid();
            if (b != null)
            {
                ClearPlaceholderState(txtISBN);
                ClearPlaceholderState(txtTitle);
                ClearPlaceholderState(txtPrice);
                ClearPlaceholderState(txtCategory);

                txtISBN.Text = b.ISBN;
                txtTitle.Text = b.Title;
                txtPrice.Text = b.Price.ToString("F2");
                txtCategory.Text = b.CategoryName;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            DataTable categories = bll.GetCategoriesForComboBox();
            DataTable publishers = bll.GetPublishersForComboBox();

            using (BookEditForm f = new BookEditForm(categories, publishers))
            {
                f.StartPosition = FormStartPosition.CenterParent;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    Book newB = f.BookData;
                    try
                    {
                        if (bll.AddBook(newB))
                        {
                            MessageBox.Show("新增成功！");
                            RefreshGrid();
                            LoadCategoryComboFromDb();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("新增失败：" + ex.Message);
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var sel = GetSelectedBookFromGrid();
            if (sel == null) { MessageBox.Show("请先选择一行"); return; }

            DataTable categories = bll.GetCategoriesForComboBox();
            DataTable publishers = bll.GetPublishersForComboBox();

            using (BookEditForm f = new BookEditForm(categories, publishers, sel))
            {
                f.StartPosition = FormStartPosition.CenterParent;

                if (f.ShowDialog() == DialogResult.OK)
                {
                    Book upd = f.BookData;
                    try
                    {
                        if (bll.UpdateBook(upd))
                        {
                            MessageBox.Show("修改成功！");
                            RefreshGrid();
                            LoadCategoryComboFromDb();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("修改失败：" + ex.Message);
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var sel = GetSelectedBookFromGrid();
            if (sel == null) { MessageBox.Show("请先选择一行"); return; }

            if (MessageBox.Show("确认删除选中图书？", "确认", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    bll.DeleteBook(sel.BookID);
                    MessageBox.Show("删除成功！");
                    RefreshGrid();
                    LoadCategoryComboFromDb();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("删除失败：" + ex.Message);
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "搜索图书名称、作者或ISBN...";
            txtSearch.ForeColor = Color.Gray;

            InitializePlaceholders();

            cbCategory.SelectedIndex = 0;
            RefreshGrid();
        }
    }
}