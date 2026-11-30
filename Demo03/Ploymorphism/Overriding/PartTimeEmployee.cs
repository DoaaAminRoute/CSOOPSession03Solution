using System;
using System.Collections.Generic;
using System.Text;

namespace Demo03.Ploymorphism.Overriding
{
	internal class PartTimeEmployee : Employee
	{
		public decimal HourlyRate { get;  }
		public int CountOfHours { get;  }

		public PartTimeEmployee(int id, string name, decimal hourlyRate, int countOfHours) :base(id, name)
		{
			if (hourlyRate < 0)
				throw new ArgumentOutOfRangeException(nameof(hourlyRate), "Rate Can not be negative value ..");
			if (countOfHours < 0)
				throw new ArgumentOutOfRangeException(nameof(countOfHours), "Hours Can not be negative value ..");

			HourlyRate = hourlyRate;
			CountOfHours = countOfHours;
		}
		public override decimal CalculateSalary()
		{
			return HourlyRate * CountOfHours;
		}
	}
}
