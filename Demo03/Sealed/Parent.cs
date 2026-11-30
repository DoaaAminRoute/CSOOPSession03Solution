using System;
using System.Collections.Generic;
using System.Text;

namespace Demo03.Sealed
{
	internal class Parent
	{
		public  virtual int X { get; set; }
		public  virtual void Display()
		{
			Console.WriteLine("Hello From Parent");
		}
	}

	class Child : Parent
	{
		public sealed override int X { get => base.X; set => base.X = value; }
		public sealed override void Display()
		{
			Console.WriteLine("Hello From Child");
		}
	}

	sealed class GrandChild : Child
	{
		//public override int X { get => base.X; set => base.X = value; }
		//public override void Display()
		//{
		//	base.Display();
		//}
	}

	//class GrandGrandChild : Parent
	//{

	//}
}
