namespace Food_Hub.Core.Entities
{
    public class RestaurantCategory
    {
        public int RestaurantCategoryId { get; set; }
        public string RestaurantId { get; set; }
        public int CategoryOfRestaurantId { get; set; }
        public bool IsDeleted { get; set; }
        public virtual Restaurant Restaurant { get; set; }
        public virtual CategoryOfRestaurant CategoryOfRestaurant { get; set; }
    }
}
