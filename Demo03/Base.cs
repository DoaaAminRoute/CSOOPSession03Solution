using System;
using System.Collections.Generic;
using System.Text;

namespace Demo03
{
	internal class Base
	{
		public virtual void Show(object obj)
		{
			Console.WriteLine("Base(Object)");
		}
	}

	class Derived : Base
	{
		public override void Show(object obj)
		{
			Console.WriteLine("Child(Objetc");
		}

		public  void Show(string str)
		{
			Console.WriteLine("Child(string)");
		}
	}
}
