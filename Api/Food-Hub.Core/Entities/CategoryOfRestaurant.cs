namespace Food_Hub.Core.Entities
{
    public class CategoryOfRestaurant
    {
        public int CategoryOfRestaurantId { get; set; }
        public string CategoryOfRestaurantName { get; set; }
        public bool IsDeleted { get; set; }
        public virtual ICollection<RestaurantCategory> RestaurantCategories { get; set; } = new List<RestaurantCategory>();
    }
}
