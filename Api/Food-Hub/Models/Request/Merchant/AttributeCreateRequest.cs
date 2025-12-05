using Food_Hub.Application.Models.Dto;

namespace Food_Hub.Models.Request.Merchant
{
	public class AttributeCreateRequest
	{
		public List<AttributeDto> Attributes { get; set; }= new List<AttributeDto>();
	}
}
