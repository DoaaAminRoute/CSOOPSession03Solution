using System;
using System.Collections.Generic;
using System.Text;

namespace Demo03.Ploymorphism.Overloading
{
	internal class Money
	{

		public decimal Amount { get;  }
		public string Currency { get; } = default!;
		public Money(decimal amount, string currency)
		{
			Amount = amount;
			Currency = currency;
		}
		public override string ToString()
		{
			return $"{Amount} {Currency}";
		}

		#region Operator Overloading

		// Operator Overloading : Method Must Be Public, Class Memeber[Static], And Return The Same Type
		// +

		// total = price + tax;

		public static Money operator +(Money left, Money right) // Amount + Curreny
		{
			if (left.Currency != right.Currency)
				throw new InvalidOperationException("Can not Add Different Currencies");

			return new Money(left.Amount + right.Amount, left.Currency);

		}
		public static Money operator -(Money left, Money right) // Amount + Curreny
		{
			if (left.Currency != right.Currency)
				throw new InvalidOperationException("Can not Add Different Currencies");

			return new Money(left.Amount - right.Amount, left.Currency);

		}

		public static bool operator <=(Money left, Money right)
		{
			return left.Amount == right.Amount;
		}
		public static bool operator >=(Money left, Money right)
		{
			return left.Amount == right.Amount;
		}

		#endregion

		#region Casting Operator Overloading

		public static /*decimal*/ explicit operator decimal(Money m)
		{
			return m?.Amount ?? 0m;
		}

		#endregion
	}
}
