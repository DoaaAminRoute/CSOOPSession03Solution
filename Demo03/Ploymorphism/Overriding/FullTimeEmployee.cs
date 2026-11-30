using System;
using System.Collections.Generic;
using System.Text;

namespace Demo03.Ploymorphism.Overriding
{
	internal class FullTimeEmployee : Employee
	{
		public decimal MonthlySalary { get;  }
		public decimal Bonus { get;  }
		public FullTimeEmployee(int id, string name, decimal monthlySalary, decimal bonus) : base(id, name)
		{
			if (monthlySalary < 0)
				throw new ArgumentOutOfRangeException(nameof(monthlySalary), "Salary Cannot be negative value..");
			if (bonus < 0)
				throw new ArgumentOutOfRangeException(nameof(bonus), "Bonus Cannot be negative value..");

			MonthlySalary = monthlySalary;
			Bonus = bonus;
		}

		// HIDING
		// New 
		// Static Poly | Compl
		// Static Binded Method : Will Bind Function Call Based On Reference Not Object [Early Binding]
		public new void PrintInfo()
		{
			Console.WriteLine($"Full Employee #{Id} - {Name} - {MonthlySalary} - {Bonus}");
		}


		// Replace parent version
		public override decimal CalculateSalary()
		{
			return MonthlySalary + Bonus;
		}
		public override int Sum()
		{
			return base.Sum() + 30;
		}

	}
}
