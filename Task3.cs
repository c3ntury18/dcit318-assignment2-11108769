
using System;

namespace Task3_Interfaces_Project
{
    // Define an interface called IMovable with a method Move().
    interface IMovable
    {
        void Move();
    }

    // Create a class Car that implements IMovable and prints "Car is moving" when Move() is called.
    class Car : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Car is moving");
        }
    }

    // Create a class Bicycle that implements IMovable and prints "Bicycle is moving" when Move() is called.
    class Bicycle : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Bicycle is moving");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // In the Main method, create instances of Car and Bicycle, and call the Move() method on each instance.
            IMovable car = new Car();
            IMovable bicycle = new Bicycle();

            Console.WriteLine("Demonstrating Interfaces:");
            car.Move();
            bicycle.Move();

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();
        }
    }
}


