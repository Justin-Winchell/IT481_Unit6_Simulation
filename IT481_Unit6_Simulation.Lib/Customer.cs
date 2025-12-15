using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT481_Unit6_Simulation.Lib
{
    public class Customer
    {
        public int Id { get; }
        public int NumberOfItems { get; set; }
        private DressingRooms _rooms;

        public Customer(int id, DressingRooms dressingRooms, int numberOfItems = 0)
        {
            Id = id;
            _rooms = dressingRooms;
            NumberOfItems = numberOfItems;
        }

        private void RunSync()
        {
            _rooms.RequestRoom(this).Wait();
        }

        public Thread StartThread()
        {
            Thread t = new Thread(RunSync);
            t.Start();
            return t;
        }
    }
}

