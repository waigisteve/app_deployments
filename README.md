# Library.Console

## Overview

The `Library.Console` project is a console application that serves as an entry point for users to interact with a calculator and perform basic arithmetic operations. It is part of a larger application that manages library data, including patrons and loans.

## Purpose

The primary purpose of this console application is to provide a user-friendly interface for performing calculations and managing library-related functionalities. Users can add, subtract, multiply, divide, and calculate factorials through a simple menu-driven interface.

## Files

- **Program.cs**: The main entry point of the application. It sets up dependency injection, configures services, and implements the calculator menu.
- **Calculator.cs**: Contains the `Calculator` class with methods for basic arithmetic operations: `Add`, `Subtract`, `Multiply`, `Divide`, and `Factorial`.
- **ConsoleApp.cs**: Defines the `ConsoleApp` class, which may contain methods for running the console application and interacting with the user.
- **appSettings.json**: Configuration settings in JSON format, loaded into the application at runtime.

## Usage

1. Clone the repository:

   ```bash
   git clone https://github.com/waigisteve/build-applications-w-copilot-agent-mode.git
   ```

2. Navigate to the `Library.Console` directory:

   ```bash
   cd build-applications-w-copilot-agent-mode/src/Library.Console
   ```

3. Run the application:

   ```bash
   dotnet run
   ```

4. Follow the on-screen menu to perform calculations or exit the application.

## Dependencies

This project uses the following NuGet packages:

- Microsoft.Extensions.DependencyInjection
- Microsoft.Extensions.Configuration

Ensure that these packages are installed before running the application.

## Contributing

Contributions are welcome! Please feel free to submit a pull request or open an issue for any suggestions or improvements.

## License

This project is licensed under the MIT License. See the LICENSE file for more details