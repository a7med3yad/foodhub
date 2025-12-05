using Food_Hub.Application.Models.Dto;
using Food_Hub.Core.Enums;

namespace Food_Hub.Application.Models.Input.Merchant;

public class ProductInput
{
	public string Id { get; set; }
	public string ProductName { get; set; }
	public string ProductDescription { get; set; }
	public string Price { get; set; }
	public ICollection<AttributeDto>? Attributes { get; set; } = new List<AttributeDto>();
	public ICollection<FoodCategory>? Categories { get; set; } = new List<FoodCategory>();
}