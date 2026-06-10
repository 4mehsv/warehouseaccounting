using System;
using System.Collections.Generic;
using System.Text;

namespace warehouseaccounting
{
    public class Supplier
    {
        public int Id { get; set; }
        string title;
        string inn;
        string person;
        string number;

        public string Title { get { return title; } set { title = value; } }
        public string INN { get { return inn; } set { inn = value; } }
        public string Person { get { return person; } set { person = value; } }
        public string Number { get { return number; } set { number = value; } }

        public Supplier(int Id, string title, string inn, string person, string number)
        {
            this.Id = Id;
            Title = title;
            INN = inn;
            Person = person;
            Number = number;
        }
        public override string ToString()
        {
            return $"{Id} {Title} {INN} {Person} {Number}";
        }
    }
}
