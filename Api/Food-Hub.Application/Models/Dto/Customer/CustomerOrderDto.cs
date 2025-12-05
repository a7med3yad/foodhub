using Food_Hub.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Food_Hub.Application.Models.Dto.Customer
{
	public class CustomerOrderDto
	{
		public int OrderId { get; set; }

		public string MerchantId { get; set; }
		public string MerchantName { get; set; }
		public DateTime OrderDate { get; set; }
		public decimal? TotalAmount { get; set; }
		public string Status { get; set; }
		public string billingAddress { get; set; }
		public List<OrderItemDto> OrderItems { get; set; } = new List<OrderItemDto>();
	}
}
