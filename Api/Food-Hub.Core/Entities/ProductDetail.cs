namespace Food_Hub.Core.Entities
{
    public class ProductDetail
    {
        public int ProductDetailId { get; set; }
        public int ProductId { get; set; }
        public decimal ProductDetailPrice { get; set; }
        public int? AvailableQuantity { get; set; }
        public bool IsDeleted { get; set; }
        public virtual Product Product { get; set; }
        public virtual ICollection<ProductOrder> ProductOrders { get; set; } = new List<ProductOrder>();
        public virtual ICollection<ProductDetailAttribute> ProductDetailAttributes { get; set; } = new List<ProductDetailAttribute>();
    }
}
