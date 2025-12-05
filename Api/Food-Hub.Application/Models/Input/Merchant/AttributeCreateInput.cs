using Food_Hub.Application.Models.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Food_Hub.Application.Models.Input.Merchant
{
	public class AttributeCreateInput
	{
		public List<AttributeDto> Attributes { get; set; } = new List<AttributeDto>();

	}
}
