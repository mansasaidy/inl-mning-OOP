

namespace inlämning_OOP
{
    public class BankAccount
    {
        // Privat fält (kan inte nås utanför klassen direkt)
        private decimal balance;

        // Publikt egenskap (endast läsbar)
        public string AccountNumber { get; private set; }

        // Konstruktor
        public BankAccount(string accountNumber, decimal initialBalance = 0)
        {
            AccountNumber = accountNumber;
            balance = initialBalance;
        }

        // Sätta in pengar
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Beloppet måste vara större än 0.");
                return;
            }
            balance += amount;
            Console.WriteLine($"Insättning: {amount} kr. Nytt saldo: {balance} kr.");
        }

        // Ta ut pengar
        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Beloppet måste vara större än 0.");
                return;
            }
            if (amount > balance)
            {
                Console.WriteLine("Otillräckligt saldo!");
                return;
            }
            balance -= amount;
            Console.WriteLine($"Uttag: {amount} kr. Nytt saldo: {balance} kr.");
        }

        // Hämta saldo (endast läsa)
        public decimal GetBalance()
        {
            return balance;

        }
    }
}
