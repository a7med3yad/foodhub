namespace Food_Hub.Core.Entities
{
    public class ProductCategory
    {
        public int ProductId { get; set; }
        public int CategoryOfProductId { get; set; }
        public bool IsDeleted { get; set; }
        public virtual Product Product { get; set; }
        public virtual CategoryOfProduct Category { get; set; }
    }
}
