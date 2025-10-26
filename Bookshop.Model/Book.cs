using System;

namespace Bookshop.Model
{
    public class Book
    {
        public int BookID { get; set; }
        public string ISBN { get; set; } = "";
        public string Title { get; set; } = "";
        public decimal Price { get; set; } = 0m;
        public int PublisherID { get; set; } = 0;
        public string PublisherName { get; set; } = "";
        public int CategoryID { get; set; } = 0;
        public string CategoryName { get; set; } = "";
        public DateTime? PublishDate { get; set; }
        public int? Pages { get; set; }
        public string Language { get; set; } = "中文";
        public string Description { get; set; } = "";
        public int Stock { get; set; } = 0;
        public bool IsActive { get; set; } = true;
    }
}