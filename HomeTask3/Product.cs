using System;

namespace HomeTask3
{
    public class Product
    {
        public string? name;
        public double? price;
        public int quantity;
        public Product( string name, double price, int quantity )
        {
            this.name = name;
            this.price = price;
            this.quantity = quantity;
        }
        public void PrintProduct()
        {
            System.Console.WriteLine($"Fruit: {name}\nprice: {price}\n{quantity} pcs"); 
        }
    }
}
