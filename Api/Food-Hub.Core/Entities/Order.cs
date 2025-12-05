using Food_Hub.Core.Enums;

namespace Food_Hub.Core.Entities
{
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal? TotalPrice { get; set; }
        public decimal? Tax { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? DeletedDate { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public int? DeletedBy { get; set; }
        public OrderState OrderStatus { get; set; }
        public int BillingAddressId { get; set; }
        public decimal? PaidMoney { get; set; }
        public string CustomerId { get; set; }
        public string MerchantId { get; set; }
        public virtual Address BillingAddress { get; set; }
        public virtual ApplicationUser Customer { get; set; }
        public virtual ApplicationUser Merchant { get; set; }
        public virtual ICollection<ProductOrder> ProductOrders { get; set; } = new List<ProductOrder>();
    }
}
