
using Task_2;

Account heikkiAccount = new Account("Heikki's account", 1000.0);
Account personalAccount = new Account("Personal account", 0.0);

heikkiAccount.Withdraw(100.0);
personalAccount.Deposit(100.0);

Console.WriteLine(heikkiAccount.ToString());
Console.WriteLine(personalAccount.ToString());