namespace Food_Hub.Core.Entities
{
    public class ProductPhoto
    {
        public int ProductPhotoId { get; set; }
        public int ProductId { get; set; }
        public string ImageUrl { get; set; }
        public bool IsMain { get; set; }
        public virtual Product Product { get; set; }
    }
}
