
namespace inlämning_OOP
{
    //Här ska jag skapa en klass
    public class Person

    {
        public string Name;
        public int Age;
    }

    //Här skapar jag en subklass som ska arva från person
    class Student : Person
    {
        public string StudentId;
        public void PrintStudentInfo()
        {
            Console.WriteLine($"Namn: {Name}, Ålder: {Age}, StudentId: {StudentId}");
        }
    }
}
