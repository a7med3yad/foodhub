namespace Food_Hub.Application.Models.Dto.Merchant
{
	public class RestaurantOrderDto
	{
		public int OrderId { get; set; }
		public string CustomerId { get; set; }
		public string CustomerName { get; set; }
		public DateTime OrderDate { get; set; }
		public decimal? TotalAmount { get; set; }
		public string Status { get; set; }
		public List<OrderItemDto> OrderItems { get; set; } = new List<OrderItemDto>();
	}
}