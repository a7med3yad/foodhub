namespace Food_Hub.Core.Entities
{
    public class Customer
    {
        public string UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public bool IsDeleted { get; set; }
        public virtual ApplicationUser User { get; set; }
    }
}
