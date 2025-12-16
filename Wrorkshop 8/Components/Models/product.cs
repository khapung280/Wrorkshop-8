namespace Wrorkshop_8.Components.Models
{
    public class Product
    {
        public required string Name { get; set; }
        public decimal Price { get; set; }
        public int Likes { get; set; }
        public required string ImageUrl { get; set; }
    }
}
