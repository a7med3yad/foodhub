namespace Food_Hub.Core.Entities
{
    public class CategoryOfProduct
    {
        public int CategoryOfProductId { get; set; }
        public string CategoryOfProductName { get; set; }
        public bool IsDeleted { get; set; }
        public virtual ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
    }
}
