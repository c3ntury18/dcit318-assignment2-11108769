
using System;

namespace Task1_Inheritance_Project
{
    // Define a base class called Animal with a method MakeSound() that prints "Some generic sound".
    class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Some generic sound");
        }
    }

    // Create a derived class Dog that overrides the MakeSound() method to print "Bark".
    class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Bark");
        }
    }

    // Create another derived class Cat that overrides the MakeSound() method to print "Meow".
    class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Meow");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // In the Main method, create instances of Animal, Dog, and Cat, and call the MakeSound() method on each instance.
            Animal genericAnimal = new Animal();
            Dog dog = new Dog();
            Cat cat = new Cat();

            Console.WriteLine("Demonstrating Inheritance and Method Overriding:");
            Console.Write("Generic Animal makes sound: ");
            genericAnimal.MakeSound();

            Console.Write("Dog makes sound: ");
            dog.MakeSound();

            Console.Write("Cat makes sound: ");
            cat.MakeSound();

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();
        }
    }
}


