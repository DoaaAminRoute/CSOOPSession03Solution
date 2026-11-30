using System;
using System.Collections.Generic;
using System.Text;

namespace Demo03.Ploymorphism.Overriding
{
	internal class Employee
	{
		public int Id { get;  }
		public string Name { get;  } = default!;
		public Employee(int id, string name)
		{
			Id = id;
			Name = name;
		}

		// Not Virtual Method   --- STATIC POLYMOPHISM ---
		// At Compilation Time
		// parent = child
		// Calling Based On Reference Type Not Object Type
		// Hidding Using NEw KEy in Childern
		// Static Binded Method : Will Bind Function Call Based On Reference Not Object [Early Binding]
		public void PrintInfo()
		{
			Console.WriteLine($"Employee #{Id} - {Name}");
		}

		// Virtual Method   --- Dynamic Ploymorphism ---
		// At RunTime
		// Calling At RunTime Based On Type Of Object Not Reference


		// Dynamic Binded Method: Will Bind Function Call Based On Object Time Not Reference [Late Binding]
		public virtual decimal CalculateSalary()
		{
			return 0m;
		}

		public virtual int Sum()
		{
			return 10 + 20;
		}
	}
}
