using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace IT481_Unit6_Simulation.Lib
{
    public class DressingRooms
    {
        int rooms;
        Semaphore semaphore;
        double waitTimer;
        double runTimer;
        private static Random rand = new Random();

        //constructor that initializes the number of dressing rooms with a default value of 3
        public DressingRooms(int numberOfRooms = 3)
        {
            rooms = numberOfRooms;
            semaphore = new Semaphore(numberOfRooms, numberOfRooms);
            waitTimer = 0;
            runTimer = 0;
        }

        public async Task RequestRoom(Customer customer)
        {
            //1 simulated minute = 1 second real time
            const int scale = 1000;

            //start the wait timer
            Stopwatch waitWatch = Stopwatch.StartNew();
            Console.WriteLine($"Customer {customer.Id} is requesting a dressing room.");
            semaphore.WaitOne(); //wait for an available room
            waitWatch.Stop(); //stop the wait timer

            waitTimer += waitWatch.Elapsed.TotalSeconds; //total wait time in seconds (1 second = 1 minute)
            Console.WriteLine($"Customer {customer.Id} has entered a dressing room after waiting {waitWatch.Elapsed.TotalSeconds:F2} minutes.");

            Stopwatch runWatch = Stopwatch.StartNew(); //start the run timer

            //determine number of items to try on (random if 0)
            int itemsToTryOn = customer.NumberOfItems;
            if (itemsToTryOn == 0)
            {
                itemsToTryOn = rand.Next(1, 7); //1 - 6 items per store policy
                customer.NumberOfItems = itemsToTryOn;
            }
            else
            {
                //allow forced number for load testing
                itemsToTryOn = customer.NumberOfItems;
            }

            // Simulate time spent in dressing room based on number of items
            int timePerItem = rand.Next(1, 4); //1 - 3 minutes per item
            Console.WriteLine($"Customer {customer.Id} is trying on {itemsToTryOn} items");
            Thread.Sleep(itemsToTryOn * timePerItem * scale); //scaled sleep - 1 second = 1 minute
            runWatch.Stop();

            runTimer += runWatch.Elapsed.TotalSeconds; //total run time
            Console.WriteLine($"Customer {customer.Id} is leaving the dressing room after {runWatch.Elapsed.TotalSeconds:F0} minutes.");
            semaphore.Release();
        }

            //average wait and run times
            public double AverageWaitTime(int totalCustomers) => waitTimer / totalCustomers;
            public double AverageRunTime(int totalCustomers) => runTimer / totalCustomers;
    }

}
    
        



