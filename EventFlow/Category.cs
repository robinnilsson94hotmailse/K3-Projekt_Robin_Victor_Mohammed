using System;

namespace EventFlow
{
    public class Category
    {
        public int CategoryId { get; }
        public string CategoryName { get; }

        public Category(int categoryId, string categoryName)
        {
            CategoryId = categoryId;
            CategoryName = categoryName;
        }
    }
}