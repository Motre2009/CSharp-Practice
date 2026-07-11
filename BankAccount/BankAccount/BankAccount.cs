using System;

class BankAccount
{
    private decimal balance;

    public BankAccount(decimal initialBalance)
    {
        if (initialBalance < 0) { throw new ArgumentException("Initial balance cannot be negative"); }

        balance = initialBalance;
    }

    public void Deposit(decimal amount) 
    {
        if (amount <= 0) { throw new ArgumentException("Deposit amount must be greater than zero."); }

        balance += amount;
        Console.WriteLine("Deposited: " + amount + ". Current balance: " + balance);
    }

    public void Withdraw(decimal amount) {
        if (amount <= 0) { throw new ArgumentException("Withdrawal amount must be greater than zero."); } 

        if (amount > balance) { throw new InvalidOperationException("Insuficient funds."); }

        balance -= amount;
        Console.WriteLine("Withdrawn: " + amount + ". Current balance: " + balance);
    }

    public decimal GetBalance() { return balance; }
}

class Balance
{
    static void Main()
    {
        try
        {
            BankAccount account = new BankAccount(1000);
            account.Deposit(500);
            account.Withdraw(200);
            Console.WriteLine("Final balance: " + account.GetBalance());
        }
        catch (Exception e) 
        { 
            Console.WriteLine("Error: " + e.Message);
        }
    }
}
