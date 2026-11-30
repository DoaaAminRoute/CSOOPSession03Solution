using Demo03.DiscountSystem;
using Demo03.Ploymorphism;
using Demo03.Ploymorphism.Overloading;
using Demo03.Ploymorphism.Overriding;

namespace Demo03
{
	internal class Program
	{
		public static void ProccessEmployee(Employee employee) // PartTimeEmployee
		{
			if (employee is not null)
			{
				employee.PrintInfo(); // 
				employee.CalculateSalary();
			}
		}
		static void Main(string[] args)
		{
			#region Methods Over Loading
			#region Example 01

			//Calculator calculator = new Calculator();

			//Console.WriteLine(calculator.Add(10, 20));
			//Console.WriteLine(calculator.Add(10, 20, 30));
			//Console.WriteLine(calculator.Add(10.0, 5));
			//Console.WriteLine(calculator.Add(10, 5.0)); 

			#endregion

			#region Example 01
			//Logger log = new Logger();
			//log.Log("User Loged in");
			//log.Log("File not Found", "Warnning");
			//log.Log("Server Started", "INFO", DateTime.Now); 
			#endregion
			#endregion

			#region Operator Overloading

			//Money price = new Money(100.00m, "EGP");
			//Money tax = new Money(14.00m, "EGP");

			//Money total = price + tax; // Money + Money

			//Console.WriteLine($"Total = {total}"); 

			#endregion

			#region Cating Operator overloading
			//object obj = 5m;
			//decimal y = (decimal)obj;

			//Money money = new Money(5000m, "EGP");
			//decimal value = (decimal)money;

			//Console.WriteLine(value);
			#endregion

			#region Method Hidding Using new keyword

			////Employee employee = new Employee(30, "Ahmed");
			////employee.PrintInfo();

			////FullTimeEmployee fullTimeEmployee = new FullTimeEmployee(10, "Salma", 10000m, 200m);
			////fullTimeEmployee.PrintInfo(); // Calling Based On Refernce Type


			////PartTimeEmployee partTimeEmployee = new PartTimeEmployee(20, "Mohamed", 300m, 24);
			////partTimeEmployee.PrintInfo();

			//Console.WriteLine("================================================");

			//Employee employee = new FullTimeEmployee(1, "Doaa", 1000m, 200m);
			//employee.PrintInfo(); // Based On Reference Type Not Object Type [Static Polymorphism] 

			#endregion

			#region Method Overriding [Dynamic Poly]
			////FullTimeEmployee fullTimeEmployee = new FullTimeEmployee(1, "Ahmed", 1000m, 100m);
			////Console.WriteLine(fullTimeEmployee.CalculateSalary()); // Dynamic Poly [Runtime] Calling Based On Object "FullTimeEmployee" Not Reference

			////Console.WriteLine("==========================================");

			////PartTimeEmployee partTimeEmployee = new PartTimeEmployee(2, "Mohmaed", 400m, 40);
			////Console.WriteLine(partTimeEmployee.CalculateSalary());// Dynamic Poly [Runtime] Calling Based On Object "PartTimeEmployee" Not Reference

			//Console.WriteLine("==========================================");

			//Employee fullEmployee = new FullTimeEmployee(1, "Ahmed", 1000m, 100m);
			//fullEmployee.PrintInfo(); // Static new
			//Console.WriteLine(fullEmployee.CalculateSalary()); // Dynamic

			//Employee partEmployee = new PartTimeEmployee(2, "Mohmaed", 400m, 40);
			//partEmployee.PrintInfo();
			//Console.WriteLine(partEmployee.CalculateSalary());
			#endregion

			#region Binding

			//Employee[] employees =
			//{
			//	new FullTimeEmployee(1, "Ahmed", 12000m, 200m),
			//	new PartTimeEmployee(2, "Salma", 200m , 20),
			//	new Employee(3, "Unknwon")
			//};

			//foreach (Employee emp in employees)
			//{
			//	emp.PrintInfo(); // always The Parent Version
			//	Console.WriteLine($"Salary: {emp.CalculateSalary()} EGP"); // 
			//	Console.WriteLine("=======================================");
			//} 

			//FullTimeEmployee fullTimeEmployee = new FullTimeEmployee(1, "Ahmed", 1000m, 100m);
			//fullTimeEmployee.PrintInfo();
			//ProccessEmployee(fullTimeEmployee);

			//PartTimeEmployee partTimeEmployee = new PartTimeEmployee(2, "Mohmaed", 400m, 40);
			//ProccessEmployee(partTimeEmployee);

			//Derived b = new Derived();
			//b.Show("Hello");

			#endregion

			#region DiscountSystem

			//decimal orginalPrice = 200m;

			//DiscountCard[] cards =
			//{
			//	new GoldCard("Ahmed"),
			//	new StudentCard("Salma", 50m)
			//};


			//Console.WriteLine($"Original Price: {orginalPrice} EGP \n");

			//Console.WriteLine("=============================================");

			//foreach(DiscountCard card in cards)
			//{
			//	Console.WriteLine($"{card.OwnerName} ({card.Discribe()})");
			//	Console.WriteLine($"     Pays: {Checkout(card, orginalPrice)} EGP");
			//	Console.WriteLine();
			//}

			//Console.WriteLine("=============================================");


			#endregion



		}

		public static decimal Checkout(DiscountCard card, decimal price)
		{
			if(card is null)
			{
				Console.WriteLine("Card Can not be null");
				return 0m;
			}

			if(price <= 0)
			{
				Console.WriteLine("Price Can not be Zero Or negative");
				return 0m;
			}

			return card.ApplyDiscount(price);
		}
	}
}
