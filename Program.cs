// See https://aka.ms/new-console-template for more information
using Encapsulation;

// Create a BankAccount object
BankAccount account = new BankAccount("ACC-123456", 1000.00);

// Display the account number
Console.WriteLine($"Account Number: {account.AccountNumber}");

// Display initial balance
Console.WriteLine($"Initial Balance: ${account.Balance:F2}");
Console.WriteLine();

// Deposit money
account.Deposit(500.00);
Console.WriteLine();

// Withdraw money
account.Withdraw(300.00);
Console.WriteLine();

// Print the remaining balance
Console.WriteLine($"Remaining Balance: ${account.Balance:F2}");
