using System;
using System.Data;
using System.Data.SqlClient;
using Bookshop.Model;
using System.Collections.Generic;

namespace Bookshop.DAL
{
    public class BookDAL
    {
        public List<Book> GetAllBooks()
        {
            List<Book> books = new List<Book>();
            string sql = @"SELECT 
                b.BookID, b.ISBN, b.Title, b.Price, 
                b.PublisherID, p.Name AS PublisherName,
                b.CategoryID, c.CategoryName,
                b.PublishDate, b.Pages, b.Language, b.Description, b.IsActive,
                ISNULL(i.Stock, 0) AS Stock
                FROM Book b
                LEFT JOIN Publisher p ON b.PublisherID = p.PublisherID
                LEFT JOIN Category c ON b.CategoryID = c.CategoryID
                LEFT JOIN Inventory i ON b.BookID = i.BookID
                ORDER BY b.BookID DESC";

            DataTable dt = SQLHelper.ExecuteDataTable(sql);
            foreach (DataRow row in dt.Rows)
            {
                books.Add(DataRowToBook(row));
            }
            return books;
        }

        public List<Book> GetBooksByCategoryName(string categoryName)
        {
            List<Book> books = new List<Book>();
            string sql = @"SELECT 
                b.BookID, b.ISBN, b.Title, b.Price, 
                b.PublisherID, p.Name AS PublisherName,
                b.CategoryID, c.CategoryName,
                b.PublishDate, b.Pages, b.Language, b.Description,
                ISNULL(i.Stock, 0) AS Stock, b.IsActive
                FROM Book b
                LEFT JOIN Publisher p ON b.PublisherID = p.PublisherID
                LEFT JOIN Category c ON b.CategoryID = c.CategoryID
                LEFT JOIN Inventory i ON b.BookID = i.BookID
                WHERE c.CategoryName = @CategoryName
                ORDER BY b.BookID DESC";

            SqlParameter[] p = { new SqlParameter("@CategoryName", categoryName) };
            DataTable dt = SQLHelper.ExecuteDataTable(sql, p);
            foreach (DataRow row in dt.Rows)
            {
                books.Add(DataRowToBook(row));
            }
            return books;
        }

        public List<Book> SearchBooks(string keyword)
        {
            List<Book> books = new List<Book>();
            string sql = @"SELECT 
                b.BookID, b.ISBN, b.Title, b.Price, 
                b.PublisherID, p.Name AS PublisherName,
                b.CategoryID, c.CategoryName,
                b.PublishDate, b.Pages, b.Language, b.Description,
                ISNULL(i.Stock, 0) AS Stock, b.IsActive
                FROM Book b
                LEFT JOIN Publisher p ON b.PublisherID = p.PublisherID
                LEFT JOIN Category c ON b.CategoryID = c.CategoryID
                LEFT JOIN Inventory i ON b.BookID = i.BookID
                WHERE b.Title LIKE '%' + @Keyword + '%' 
                   OR b.ISBN LIKE '%' + @Keyword + '%'
                   OR b.Description LIKE '%' + @Keyword + '%'
                   OR p.Name LIKE '%' + @Keyword + '%'
                ORDER BY b.BookID DESC";

            SqlParameter[] p = { new SqlParameter("@Keyword", keyword) };
            DataTable dt = SQLHelper.ExecuteDataTable(sql, p);
            foreach (DataRow row in dt.Rows)
            {
                books.Add(DataRowToBook(row));
            }
            return books;
        }

        public List<string> GetAllCategories()
        {
            List<string> categories = new List<string>();
            string sql = "SELECT CategoryName FROM Category ORDER BY CategoryName";
            DataTable dt = SQLHelper.ExecuteDataTable(sql);
            foreach (DataRow row in dt.Rows)
            {
                categories.Add(row["CategoryName"].ToString());
            }
            return categories;
        }

        public bool CategoryExists(string categoryName)
        {
            string sql = "SELECT COUNT(1) FROM Category WHERE CategoryName = @CategoryName";
            SqlParameter[] p = { new SqlParameter("@CategoryName", categoryName) };
            object result = SQLHelper.ExecuteScalar(sql, p);
            return result != null && Convert.ToInt32(result) > 0;
        }

        public int AddBook(Book book)
        {
            string sql = @"INSERT INTO Book 
                (ISBN, Title, Price, PublisherID, CategoryID, PublishDate, Pages, Language, Description, IsActive)
                VALUES (@ISBN, @Title, @Price, @PublisherID, @CategoryID, @PublishDate, @Pages, @Language, @Description, @IsActive);
                SELECT SCOPE_IDENTITY();";

            SqlParameter[] p =
            {
                new SqlParameter("@ISBN", book.ISBN),
                new SqlParameter("@Title", book.Title),
                new SqlParameter("@Price", book.Price),
                new SqlParameter("@PublisherID", book.PublisherID),
                new SqlParameter("@CategoryID", book.CategoryID),
                new SqlParameter("@PublishDate", (object)book.PublishDate ?? DBNull.Value),
                new SqlParameter("@Pages", (object)book.Pages ?? DBNull.Value),
                new SqlParameter("@Language", book.Language ?? (object)DBNull.Value),
                new SqlParameter("@Description", book.Description ?? (object)DBNull.Value),
                new SqlParameter("@IsActive", book.IsActive)
            };

            object result = SQLHelper.ExecuteScalar(sql, p);
            int newBookId = result != null ? Convert.ToInt32(result) : 0;

            // 初始化库存
            if (newBookId > 0 && book.Stock >= 0)
            {
                UpdateStock(newBookId, book.Stock);
            }

            return newBookId;
        }

        public int UpdateBook(Book book)
        {
            string sql = @"UPDATE Book SET 
                ISBN=@ISBN, Title=@Title, Price=@Price, PublisherID=@PublisherID,
                CategoryID=@CategoryID, PublishDate=@PublishDate, Pages=@Pages, 
                Language=@Language, Description=@Description, IsActive=@IsActive
                WHERE BookID=@BookID";

            SqlParameter[] p =
            {
                new SqlParameter("@BookID", book.BookID),
                new SqlParameter("@ISBN", book.ISBN),
                new SqlParameter("@Title", book.Title),
                new SqlParameter("@Price", book.Price),
                new SqlParameter("@PublisherID", book.PublisherID),
                new SqlParameter("@CategoryID", book.CategoryID),
                new SqlParameter("@PublishDate", (object)book.PublishDate ?? DBNull.Value),
                new SqlParameter("@Pages", (object)book.Pages ?? DBNull.Value),
                new SqlParameter("@Language", book.Language ?? (object)DBNull.Value),
                new SqlParameter("@Description", book.Description ?? (object)DBNull.Value),
                new SqlParameter("@IsActive", book.IsActive)
            };

            int result = SQLHelper.ExecuteNonQuery(sql, p);

            // 更新库存
            if (result > 0 && book.Stock >= 0)
            {
                UpdateStock(book.BookID, book.Stock);
            }

            return result;
        }

        public int DeleteBook(int bookId)
        {
            // 先删除库存记录
            string deleteInventorySql = "DELETE FROM Inventory WHERE BookID=@BookID";
            SQLHelper.ExecuteNonQuery(deleteInventorySql, new SqlParameter("@BookID", bookId));

            // 再删除图书记录
            string deleteBookSql = "DELETE FROM Book WHERE BookID=@BookID";
            return SQLHelper.ExecuteNonQuery(deleteBookSql, new SqlParameter("@BookID", bookId));
        }

        public DataTable GetCategories()
        {
            string sql = "SELECT CategoryID, CategoryName FROM Category ORDER BY CategoryName";
            return SQLHelper.ExecuteDataTable(sql);
        }

        public DataTable GetPublishers()
        {
            string sql = "SELECT PublisherID, Name FROM Publisher ORDER BY Name";
            return SQLHelper.ExecuteDataTable(sql);
        }

        private void UpdateStock(int bookId, int stock)
        {
            string sql = @"IF EXISTS (SELECT 1 FROM Inventory WHERE BookID = @BookID)
                UPDATE Inventory SET Stock = @Stock WHERE BookID = @BookID
            ELSE
                INSERT INTO Inventory (BookID, Stock) VALUES (@BookID, @Stock)";

            SqlParameter[] parameters = {
                new SqlParameter("@BookID", bookId),
                new SqlParameter("@Stock", stock)
            };

            SQLHelper.ExecuteNonQuery(sql, parameters);
        }

        private Book DataRowToBook(DataRow row)
        {
            return new Book
            {
                BookID = Convert.ToInt32(row["BookID"]),
                ISBN = row["ISBN"].ToString(),
                Title = row["Title"].ToString(),
                Price = Convert.ToDecimal(row["Price"]),
                PublisherID = row["PublisherID"] != DBNull.Value ? Convert.ToInt32(row["PublisherID"]) : 0,
                PublisherName = row["PublisherName"] != DBNull.Value ? row["PublisherName"].ToString() : "",
                CategoryID = row["CategoryID"] != DBNull.Value ? Convert.ToInt32(row["CategoryID"]) : 0,
                CategoryName = row["CategoryName"] != DBNull.Value ? row["CategoryName"].ToString() : "",
                PublishDate = row["PublishDate"] != DBNull.Value ? Convert.ToDateTime(row["PublishDate"]) : (DateTime?)null,
                Pages = row["Pages"] != DBNull.Value ? Convert.ToInt32(row["Pages"]) : (int?)null,
                Language = row["Language"] != DBNull.Value ? row["Language"].ToString() : "中文",
                Description = row["Description"] != DBNull.Value ? row["Description"].ToString() : "",
                Stock = row["Stock"] != DBNull.Value ? Convert.ToInt32(row["Stock"]) : 0,
                IsActive = Convert.ToBoolean(row["IsActive"])
            };
        }
    }
}