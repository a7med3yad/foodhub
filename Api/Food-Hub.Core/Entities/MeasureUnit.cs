namespace Food_Hub.Core.Entities
{
    public class MeasureUnit
    {
        public int MeasureUnitId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsDeleted { get; set; }
        public virtual ICollection<ProductDetailAttribute> ProductDetailAttributes { get; set; } = new List<ProductDetailAttribute>();
    }
}
