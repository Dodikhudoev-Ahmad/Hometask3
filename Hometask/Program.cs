using Hometask; 

Account account = new Account(100.0);
account.Deposit(20.0);
Console.WriteLine(account.Balance);

Account heikkiAccount = new Account("Heikki's account", 1000.0);
Account personalAccount = new Account("Personal account", 0);

heikkiAccount.Withdraw(100.0);

personalAccount.Deposit(100.0);

Console.WriteLine(heikkiAccount.ToString());
Console.WriteLine(personalAccount.ToString());
