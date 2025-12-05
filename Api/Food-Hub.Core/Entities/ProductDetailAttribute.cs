namespace Food_Hub.Core.Entities
{
    public class ProductDetailAttribute
    {
        public int ProductDetailAttributeId { get; set; }
        public int ProductDetailId { get; set; }
        public int AttributeId { get; set; }
        public int MeasureUnitId { get; set; }
        public string Value { get; set; }
        public bool IsDeleted { get; set; }
        public virtual ProductDetail ProductDetail { get; set; }
        public virtual Attribute Attribute { get; set; }
        public virtual MeasureUnit MeasureUnit { get; set; }
    }
}
