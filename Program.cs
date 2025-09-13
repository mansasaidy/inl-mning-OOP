namespace inlämning_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student Student1 = new Student();
            Student1.Name = "Mansa";
            Student1.Age = 28;
            Student1.StudentId = "970910";
            Student1.PrintStudentInfo();


            List<BandMember> band = new List<BandMember>
            {
                new Singer("Jhus"),
                new Guitarist("Ahmed"),
                new Drummer("Alagie")
            };

            Console.WriteLine("Bandet går upp på scen:");
            foreach (var member in band)
            {
                member.Perform();
            }


            BankAccount account = new BankAccount("SE123456", 1000);

            Console.WriteLine($"Kontonummer: {account.AccountNumber}");
            Console.WriteLine($"Startsaldo: {account.GetBalance()} kr");

            account.Deposit(500);
            account.Withdraw(200);
            account.Withdraw(2000);

            Animal dog = new Dog();
            Animal cat = new Cat();

            dog.MakeSound();
            cat.MakeSound();
        }
    }
}
