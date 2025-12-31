using System;

namespace Task_1;

public class Account
{
    public double Balance { get; set;}

    public Account(double initialBalance)
    {
        Balance = initialBalance;
    }

    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Deposit amount must be positive.");
        }
        Balance += amount;
    }

    public void PrintBalance()
    {
        Console.WriteLine($"Current balance: {Balance}");
    }
}
