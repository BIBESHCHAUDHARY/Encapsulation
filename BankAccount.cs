namespace Encapsulation;

public class BankAccount
{
    // Private fields
    private string accountNumber;
    private double balance;

    // Constructor to initialize account number and balance
    public BankAccount(string accountNumber, double initialBalance = 0)
    {
        this.accountNumber = accountNumber;
        if (initialBalance > 0)
        {
            this.balance = initialBalance;
        }
        else
        {
            this.balance = 0;
        }
    }

    // AccountNumber property with only get accessor
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Balance property with get and private set
    // Set is private to prevent direct modification
    // Condition: doesn't allow negative values (allows zero)
    public double Balance
    {
        get { return balance; }
        private set
        {
            // Condition: doesn't allow negative values
            if (value >= 0)
            {
                balance = value;
            }
            else
            {
                throw new ArgumentException("Balance cannot be negative.");
            }
        }
    }

    // Deposit method
    public void Deposit(double amount)
    {
        // Verify the amount
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"Deposited ${amount:F2}. New balance: ${balance:F2}");
        }
        else
        {
            throw new ArgumentException("Deposit amount must be greater than zero.");
        }
    }

    // Withdraw method
    public void Withdraw(double amount)
    {
        // Verify the amount
        if (amount > 0)
        {
            if (balance >= amount)
            {
                balance -= amount;
                Console.WriteLine($"Withdrew ${amount:F2}. New balance: ${balance:F2}");
            }
            else
            {
                throw new InvalidOperationException("Insufficient funds. Cannot withdraw more than available balance.");
            }
        }
        else
        {
            throw new ArgumentException("Withdrawal amount must be greater than zero.");
        }
    }
}

