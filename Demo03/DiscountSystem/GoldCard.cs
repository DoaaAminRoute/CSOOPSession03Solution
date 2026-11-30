using System;
using System.Collections.Generic;
using System.Text;

namespace Demo03.DiscountSystem
{
	internal class GoldCard : DiscountCard
	{
		// Rate Fixed 20%
		public GoldCard(string ownerName) : base(ownerName, 0.20m)
		{
			
		}

		// 20% off
	}
}
