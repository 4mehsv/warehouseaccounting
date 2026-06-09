using System;
using System.Collections.Generic;
using System.Text;

namespace warehouseaccounting
{
    public class Product
    {
        int id;
        string name;
        string article;
        string category;
        string price;
        string count;

        public string Name { get { return name; } set { name = value; } }
        public string Article { get { return article; } set { article = value; } }
        public string Category { get { return category; } set { category = value; } }
        public string Price { get { return price; } set { price = value; } }
        public string Count { get { return count; } set { count = value; } }

        public Product(string name, string article, string category, string price, string count ) 
        {
            Name = name;
            Article = article;
            Category = category;
            Price = price;
            Count = count;
        }
        public override string ToString()
        {
            return $"{Name} {Article} {Category} {Price} {Count}";
        }
    }
}
