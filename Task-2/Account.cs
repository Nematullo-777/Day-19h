using System;

namespace Task_2;

public class Account
{
    public string Name { get; set; }
    public double Balance { get; set; }

    public Account(string name, double balance)
    {
        Name = name;
        Balance = balance;
    }

    public void Deposit(double amount)
    {
        Balance += amount;
    }

    public void Withdraw(double amount)
    {
        Balance -= amount;
    }

    public override string ToString()
    {
        return $"{Name} balance: {Balance}";
    }
}
