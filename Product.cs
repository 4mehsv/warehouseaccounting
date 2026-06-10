using System;
using System.Collections.Generic;
using System.Text;

namespace warehouseaccounting
{
    public class Product
    {
        public int Id { get; set; }
        string name;
        string article;
        string category;
        string price;
        int count;


        public string Name { get { return name; } set { name = value; } }
        public string Article { get { return article; } set { article = value; } }
        public string Category { get { return category; } set { category = value; } }
        public string Price { get { return price; } set { price = value; } }
        public int Count { get { return count; } set { count = value; } }

        public Product(int Id, string name, string article, string category, string price, int count ) 
        {
            this.Id = Id;
            Name = name;
            Article = article;
            Category = category;
            Price = price;
            Count = count;
        }
        public override string ToString()
        {
            return $"{Id} {Name} {Article} {Category} {Price} {Count}";
        }
    }
}
