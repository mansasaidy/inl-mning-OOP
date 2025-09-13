
namespace inlämning_OOP
{
    // Basklass
    public abstract class BandMember
    {
        public string Name { get; set; }

        public BandMember(string name)
        {
            Name = name;
        }

        // Virtuell/abstrakt metod - alla måste implementera sin version
        public abstract void Perform();
    }

    // Subklasser
    public class Singer : BandMember
    {
        public Singer(string name) : base(name) { }

        public override void Perform()
        {
            Console.WriteLine($"{Name} sjunger en låt");
        }
    }

    public class Guitarist : BandMember
    {
        public Guitarist(string name) : base(name) { }

        public override void Perform()
        {
            Console.WriteLine($"{Name} spelar gitarr");
        }
    }

    public class Drummer : BandMember
    {
        public Drummer(string name) : base(name) { }

        public override void Perform()
        {
            Console.WriteLine($"{Name} gör kaos med trummorna");
        }
    }
}
