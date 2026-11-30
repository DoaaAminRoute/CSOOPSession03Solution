using System;
using System.Collections.Generic;
using System.Text;

namespace Demo03.DiscountSystem
{
	internal class DiscountCard
	{
		public string OwnerName { get; } = default!;
		public decimal DiscountRate { get; protected set; }  // 20.25%
		public DiscountCard(string owenrName , decimal discountRate)
		{
			if (string.IsNullOrWhiteSpace(owenrName))
				throw new ArgumentException("Owner Name is required", nameof(owenrName));

			if (discountRate < 0m || discountRate > 1m)
				throw new ArgumentOutOfRangeException(nameof(discountRate), "Rate Must Be Between 0 and 1");

			OwnerName = owenrName;
			DiscountRate = discountRate;
		}

		// Default Behavior: Precentage off the price
		public virtual decimal ApplyDiscount(decimal price)
		{
			if (price < 0m)
				throw new ArgumentOutOfRangeException(nameof(price), "Price Can not be negative");

			return price - (price * DiscountRate);
		}

		public virtual string Discribe()
		{
			return $"{DiscountRate: P0} off";
		}
	}
}
