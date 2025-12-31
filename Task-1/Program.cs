
using System;
using Task_1;

Account myAccount = new Account(100.0);
myAccount.PrintBalance();
Console.WriteLine();

Console.Write("Enter amount to deposit:");
myAccount.Deposit(Convert.ToDouble(Console.ReadLine()));
myAccount.PrintBalance();