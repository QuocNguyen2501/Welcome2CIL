namespace Welcome2CIL
{
    using System;
    class Program
    {
        static void Main(string[] args)
        {
            var person = new DerivedPerson() { 
                Job = "Software Developer",
                Name = "Micheal",
                Email = "micheal@gmail.com"
            };
            Console.WriteLine($"Hello, {person.Name}!");
            Console.ReadLine();
        }
    }
}
