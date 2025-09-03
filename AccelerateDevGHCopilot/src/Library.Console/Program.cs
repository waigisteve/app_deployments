using Microsoft.Extensions.DependencyInjection;
using Library.Infrastructure.Data;
using Library.ApplicationCore;
using Microsoft.Extensions.Configuration;

var services = new ServiceCollection();

var configuration = new ConfigurationBuilder()
.SetBasePath(AppContext.BaseDirectory)
.AddJsonFile("appSettings.json")
.Build();

services.AddSingleton<IConfiguration>(configuration);

services.AddScoped<IPatronRepository, JsonPatronRepository>();
services.AddScoped<ILoanRepository, JsonLoanRepository>();
services.AddScoped<ILoanService, LoanService>();
services.AddScoped<IPatronService, PatronService>();

services.AddSingleton<JsonData>();
services.AddSingleton<ConsoleApp>();

var servicesProvider = services.BuildServiceProvider();


var consoleApp = servicesProvider.GetRequiredService<ConsoleApp>();

var calculator = new Calculator();
while (true)
{
	Console.WriteLine("\nCalculator Menu:");
	Console.WriteLine("1. Add");
	Console.WriteLine("2. Subtract");
	Console.WriteLine("3. Multiply");
	Console.WriteLine("4. Divide");
	Console.WriteLine("5. Factorial");
	Console.WriteLine("0. Exit");
	Console.Write("Select an option: ");
	var choice = Console.ReadLine();
	if (choice == "0") break;

	try
	{
		switch (choice)
		{
			case "1":
				Console.Write("Enter first number: ");
				double a1 = double.Parse(Console.ReadLine() ?? "0");
				Console.Write("Enter second number: ");
				double b1 = double.Parse(Console.ReadLine() ?? "0");
				Console.WriteLine($"Result: {calculator.Add(a1, b1)}");
				break;
			case "2":
				Console.Write("Enter first number: ");
				double a2 = double.Parse(Console.ReadLine() ?? "0");
				Console.Write("Enter second number: ");
				double b2 = double.Parse(Console.ReadLine() ?? "0");
				Console.WriteLine($"Result: {calculator.Subtract(a2, b2)}");
				break;
			case "3":
				Console.Write("Enter first number: ");
				double a3 = double.Parse(Console.ReadLine() ?? "0");
				Console.Write("Enter second number: ");
				double b3 = double.Parse(Console.ReadLine() ?? "0");
				Console.WriteLine($"Result: {calculator.Multiply(a3, b3)}");
				break;
			case "4":
				Console.Write("Enter numerator: ");
				double a4 = double.Parse(Console.ReadLine() ?? "0");
				Console.Write("Enter denominator: ");
				double b4 = double.Parse(Console.ReadLine() ?? "0");
				Console.WriteLine($"Result: {calculator.Divide(a4, b4)}");
				break;
			case "5":
				Console.Write("Enter integer for factorial: ");
				int n = int.Parse(Console.ReadLine() ?? "0");
				Console.WriteLine($"Result: {calculator.Factorial(n)}");
				break;
			default:
				Console.WriteLine("Invalid option. Try again.");
				break;
		}
	}
	catch (Exception ex)
	{
		Console.WriteLine($"Error: {ex.Message}");
	}
}
