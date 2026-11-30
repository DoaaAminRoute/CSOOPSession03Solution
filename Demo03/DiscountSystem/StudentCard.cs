using System;
using System.Collections.Generic;
using System.Text;

namespace Demo03.DiscountSystem
{
	internal class StudentCard : DiscountCard
	{
		public decimal FlatDiscount { get; }
		public StudentCard(string ownerName, decimal flatDiscount) :base(ownerName, 0m)
		{
			if (flatDiscount < 0m)
				throw new ArgumentOutOfRangeException(nameof(flatDiscount), "Flat Discount Can not be negative");
			FlatDiscount = flatDiscount;
		}

		public override decimal ApplyDiscount(decimal price)
		{
			if(price < 0m)
				throw new ArgumentOutOfRangeException(nameof(price), "Flat Discount Can not be negative");

			if (price <= FlatDiscount)
				return 0m;

			return price - FlatDiscount;
		}

		public override string Discribe()
		{
			return  $"{FlatDiscount:N2} EGP Off";
		}
	}
}
