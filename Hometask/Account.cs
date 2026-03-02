namespace Hometask
{
    public class Account
    {
        public double Balance { get; set; }
        public string? Name { get; private set; }
        public Account(double Balance)
        {
            this.Balance = Balance;
        }
        public void Deposit(double amount)
        {
            Balance = Balance + amount;
        }
        public void Withdraw(double amount)
        {
            Balance = Balance - amount;
        }
        public Account(string name, double Balance)
        {
            Name = name;
            this.Balance = Balance;
        }
        public override string ToString()
        {
            return $"{Name} balance: {Balance}";
        }
    }
}
