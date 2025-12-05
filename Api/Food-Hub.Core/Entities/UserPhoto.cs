namespace Food_Hub.Core.Entities
{
    public class UserPhoto
    {
        public string UserId { get; set; }
        public string Url { get; set; }
        public virtual ApplicationUser User { get; set; }
    }
}
