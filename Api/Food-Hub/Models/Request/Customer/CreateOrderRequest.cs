using Food_Hub.Application.Models.Dto;

namespace Food_Hub.Models.Request.Customer
{
	public class CreateOrderRequest
	{
		public List<OrderItemDto> Items { get; set; }
		//public string DeliveryAddress { get; set; }
	}
}