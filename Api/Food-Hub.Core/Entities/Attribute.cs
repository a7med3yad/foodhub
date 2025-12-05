namespace Food_Hub.Core.Entities
{
    public class Attribute
    {
        public int AttributeId { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public bool IsDeleted { get; set; }
        public virtual ICollection<ProductDetailAttribute> ProductDetailAttributes { get; set; } = new List<ProductDetailAttribute>();
    }
}
