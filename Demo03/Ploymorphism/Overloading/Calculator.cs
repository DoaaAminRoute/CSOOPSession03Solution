using System;
using System.Collections.Generic;
using System.Text;

namespace Demo03.Ploymorphism.Overloading
{
	internal class Calculator
	{
		public int Add(int a, int b)
		{
			return a + b;
		}
		public int Add(int a, int b, int c)
		{
			return a + b + c;
		}
		public double Add(int a, double b)
		{
			return a + b;
		}
		public double Add(double a, int b)
		{
			return a + b;
		}

	}
}
