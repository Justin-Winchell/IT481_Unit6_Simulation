using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT481_Unit6_Simulation.Lib
{
    public class Scenario
    {
        private readonly int _numberOfCustomers;
        private readonly int _numberofItems; //0 = random, 1-20 fixed for load testing
        private readonly DressingRooms _dressingRooms;
        private readonly List<Customer> _customers;

        public Scenario(int numberOfRooms, int numberOfCustomers, int numberofItems = 0)
        {
            _numberOfCustomers = numberOfCustomers;
            _dressingRooms = new DressingRooms(numberOfRooms);
            _customers = new List<Customer>();
            _numberofItems = numberofItems;
        }

        public void RunScenario()
        {
            Stopwatch scenarioTimer = Stopwatch.StartNew();

            // Create customers
            for (int i = 1; i <= _numberOfCustomers; i++)
            {
                Customer customer = new Customer(i, _dressingRooms, _numberofItems);
                _customers.Add(customer);
            }

            // Start all customer threads
            List<Thread> threads = new List<Thread>();
            foreach (var customer in _customers)
            {
                threads.Add(customer.StartThread());
            }

            // Wait for all threads to complete
            foreach (var t in threads)
            {
                t.Join();
            }

            scenarioTimer.Stop();

            // Display results
            double averageItems = _customers.Average(c => c.NumberOfItems);
            Console.WriteLine($"Scenario complete. Total elapsed time: {scenarioTimer.Elapsed.TotalSeconds:F0} minutes.");
            Console.WriteLine($"Average wait time per customer: {_dressingRooms.AverageWaitTime(_numberOfCustomers):F2} minutes.");
            Console.WriteLine($"Average room usage time per customer: {_dressingRooms.AverageRunTime(_numberOfCustomers):F2} minutes.");
            Console.WriteLine($"Average number of items per customer: {averageItems:F2} items.");
        }
    }
}