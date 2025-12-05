namespace Food_Hub.Application.Helpers
{
	public static class Tax
	{
		private const decimal TaxRate = 0.15m; // 15% tax rate

		public static decimal Apply(decimal amount)
		{
			return amount * TaxRate;
		}
	}
}


