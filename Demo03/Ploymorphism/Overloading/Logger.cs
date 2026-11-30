using System;
using System.Collections.Generic;
using System.Text;

namespace Demo03.Ploymorphism.Overloading
{
	internal class Logger
	{
		public void Log(string message)
		{
			Console.WriteLine($"Log: {message}");
		}
		public void Log(string message, string level)
		{
			Console.WriteLine($"Log: Level: {level.ToUpper()} - {message}");
		}
		public void Log(string message, string level, DateTime time)
		{
			Console.WriteLine($"Log: Level: {level.ToUpper()} - {message}  - time: {time:dd/MM hh:mm:ss}");
		}
	}
}
