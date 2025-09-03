# Build Applications with Copilot

## Overview

This project is designed to demonstrate the capabilities of building applications using Copilot in a C# environment. It includes a console application that provides basic arithmetic operations and factorial calculations, along with a structured architecture that separates concerns into different layers.

## Project Structure

The project is organized into several directories, each serving a specific purpose:

- **src/Library.Console**: Contains the console application files.
  - `Program.cs`: The entry point of the application, setting up dependency injection and the calculator menu.
  - `Calculator.cs`: Implements basic arithmetic operations and factorial calculation.
  - `ConsoleApp.cs`: Defines methods for running the console application and user interaction.
  - `appSettings.json`: Configuration settings for the application.
  - `README.md`: Documentation specific to the console application.

- **Library.Infrastructure.Data**: Contains data access implementations.
  - `JsonPatronRepository.cs`: Manages patron data using JSON storage.
  - `JsonLoanRepository.cs`: Manages loan data using JSON storage.
  - `JsonData.cs`: Handles loading and saving of JSON data for patrons and loans.

- **Library.ApplicationCore**: Contains the core business logic and interfaces.
  - `IPatronRepository.cs`: Interface for managing patron data.
  - `ILoanRepository.cs`: Interface for managing loan data.
  - `ILoanService.cs`: Interface for loan-related operations.
  - `LoanService.cs`: Implements loan management business logic.
  - `IPatronService.cs`: Interface for patron-related operations.
  - `PatronService.cs`: Implements patron management business logic.

## Getting Started

To get started with this project, follow these steps:

1. **Clone the Repository**: 
   ```bash
   git clone https://github.com/waigisteve/build-applications-w-copilot-agent-mode.git
   ```

2. **Navigate to the Project Directory**:
   ```bash
   cd build-applications-w-copilot-agent-mode
   ```

3. **Restore Dependencies**:
   Ensure you have the .NET SDK installed, then run:
   ```bash
   dotnet restore
   ```

4. **Run the Console Application**:
   Navigate to the `src/Library.Console` directory and run:
   ```bash
   dotnet run
   ```

## Usage

Once the application is running, you will see a calculator menu that allows you to perform the following operations:

1. Add two numbers
2. Subtract two numbers
3. Multiply two numbers
4. Divide two numbers
5. Calculate the factorial of an integer
6. Exit the application

Follow the prompts to enter your choices and numbers.

## Contributing

Contributions are welcome! If you have suggestions for improvements or new features, feel free to open an issue or submit a pull request.

## License

This project is licensed under the MIT License. See the LICENSE file for more details.