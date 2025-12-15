using System;
using IT481_Unit6_Simulation.Lib;

namespace IT481_Unit6_Simulation
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Clothing Store Dressing Room Simulation ===\n");

            // Scenario 1: 3 rooms, 10 customers 1 - 6 items (random)
            Console.WriteLine("Starting Scenario 1: 3 rooms, 10 customers, 1 - 6 items (random)");
            Scenario scenario1 = new Scenario(3, 10, 0);
            scenario1.RunScenario();
            Console.WriteLine();

            // Scenario 2: 3 rooms, 20 customers, 1 - 6 items (random)
            Console.WriteLine("Starting Scenario 2: 3 rooms, 20 customers, 1 - 6 items (random)");
            Scenario scenario2 = new Scenario(3, 20, 0);
            scenario2.RunScenario();
            Console.WriteLine();

            // Scenario 3: 5 rooms, 20 customers, 8 items each
            Console.WriteLine("Starting Scenario 3: 5 rooms, 20 customers, 8 items each");
            Scenario scenario3 = new Scenario(5, 20, 8);
            scenario3.RunScenario();
            Console.WriteLine();

            Console.WriteLine("=== Simulation Complete ===");
            Console.ReadLine(); // keep console open
        }
    }
}