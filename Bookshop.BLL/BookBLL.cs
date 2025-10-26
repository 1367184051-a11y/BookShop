using System;
using System.Collections.Generic;
using System.Data;
using Bookshop.DAL;
using Bookshop.Model;

namespace Bookshop.BLL
{
    public class BookBLL
    {
        private readonly BookDAL dal = new BookDAL();

        public List<Book> GetAllBooks() => dal.GetAllBooks();

        public List<Book> GetBooksByCategory(string category) => dal.GetBooksByCategoryName(category ?? "");

        public List<Book> SearchBooks(string keyword) => dal.SearchBooks(keyword ?? "");

        public List<string> GetAllCategories() => dal.GetAllCategories();

        public bool CategoryExists(string category) => dal.CategoryExists(category);

        public void EnsureCategoryExistsOrThrow(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("分类不能为空");
            if (!dal.CategoryExists(category))
                throw new ArgumentException($"分类 '{category}' 不存在，请先创建或选择有效分类。");
        }

        public bool AddBook(Book b)
        {
            // 基本字段校验
            if (string.IsNullOrWhiteSpace(b.Title)) throw new ArgumentException("书名不能为空");
            if (b.Price < 0) throw new ArgumentException("价格不能为负数");
            if (b.Stock < 0) throw new ArgumentException("库存不能为负数");

            // 分类必须存在
            EnsureCategoryExistsOrThrow(b.CategoryName);

            return dal.AddBook(b) > 0;
        }

        public bool UpdateBook(Book b)
        {
            if (b.BookID <= 0) throw new ArgumentException("无效的图书ID");
            if (string.IsNullOrWhiteSpace(b.Title)) throw new ArgumentException("书名不能为空");
            if (b.Stock < 0) throw new ArgumentException("库存不能为负数");

            // 分类必须存在
            EnsureCategoryExistsOrThrow(b.CategoryName);

            return dal.UpdateBook(b) > 0;
        }

        public bool DeleteBook(int bookId)
        {
            if (bookId <= 0) throw new ArgumentException("无效的图书ID");
            return dal.DeleteBook(bookId) > 0;
        }

        public DataTable GetCategoriesForComboBox()
        {
            return dal.GetCategories();
        }

        public DataTable GetPublishersForComboBox()
        {
            return dal.GetPublishers();
        }

        // 新增方法：通过ID检查分类是否存在
        public bool CategoryExists(int categoryId)
        {
            var categories = dal.GetCategories();
            foreach (DataRow row in categories.Rows)
            {
                if (Convert.ToInt32(row["CategoryID"]) == categoryId)
                    return true;
            }
            return false;
        }

        // 新增方法：通过ID检查出版社是否存在
        public bool PublisherExists(int publisherId)
        {
            var publishers = dal.GetPublishers();
            foreach (DataRow row in publishers.Rows)
            {
                if (Convert.ToInt32(row["PublisherID"]) == publisherId)
                    return true;
            }
            return false;
        }

        // 新增方法：通过ID验证分类
        public void EnsureCategoryExistsOrThrow(int categoryId)
        {
            if (categoryId <= 0)
                throw new ArgumentException("请选择有效的分类");
            if (!CategoryExists(categoryId))
                throw new ArgumentException($"选择的分类不存在，请先创建或选择有效分类。");
        }

        // 新增方法：通过ID验证出版社
        public void EnsurePublisherExistsOrThrow(int publisherId)
        {
            if (publisherId <= 0)
                throw new ArgumentException("请选择有效的出版社");
            if (!PublisherExists(publisherId))
                throw new ArgumentException($"选择的出版社不存在，请先创建或选择有效出版社。");
        }
    }
}