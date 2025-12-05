namespace Food_Hub.Core.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string RestaurantId { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public string UserId { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public virtual Restaurant Restaurant { get; set; }
        public virtual ICollection<ProductDetail> ProductDetails { get; set; } = new List<ProductDetail>();
        public virtual ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
        public virtual ICollection<ProductOrder> ProductOrders { get; set; } = new List<ProductOrder>();
        public virtual ICollection<ProductPhoto> ProductPhotos { get; set; } = new List<ProductPhoto>();
    }
}
