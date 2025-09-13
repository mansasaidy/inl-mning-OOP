
namespace inlämning_OOP
{
    // Här skapar jag en Abstrakt basklass
    public abstract class Animal
    {
        // Abstrakt metod makesound()
        public abstract void MakeSound();
    }

    // Hund
    public class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Woof!");
        }
    }

    // Katt
    public class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Meow!");
        }
    }
}
