namespace LiquorShop.Models
{
    public class Product : BaseEntity
    {
  
        public string Title { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public string ImageUrl { get; set; }
    }
}
