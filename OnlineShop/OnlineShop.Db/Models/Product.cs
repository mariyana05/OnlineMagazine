using System;

namespace OnlineShop.Db.Models
{
    public class Product
    {
        public Guid Id { get; set; }        
        public string Name { get; set; }        
        public decimal Cost { get; set; }
        public string Description { get; set; }
        public string PhotoPath { get; set; } = "/img/imgDoctor.jpg";
        

        //public Product() { }

        //public Product(Guid id, string name, int cost, string description)
        //{
        //    Id = id;
        //    Name = name;
        //    Cost = cost;
        //    Description = description;
        //}
    }

}
