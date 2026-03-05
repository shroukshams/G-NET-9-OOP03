using G_NET_9_OOP03;
using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_9_OOP03
{
    internal class Cinema
    {


        //Create a `Cinema` class that holds up to 20 tickets using a private array.
        private Ticket[] _tickets = new Ticket[20];

        // Indexer to get and set tickets
        public Ticket this[int index]
        {
            get
            {
                if (index >= 0 && index < _tickets.Length)
                {
                    return _tickets[index];
                }
                return null; // Return null if index is out of range
            }
            set
            {
                if (index >= 0 && index < _tickets.Length)
                {
                    _tickets[index] = value;
                }
                // Do nothing if index is out of range for setter
            }
        }

        // Adds a ticket to the first available slot
        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < _tickets.Length; i++)
            {
                if (_tickets[i] == null)
                {
                    _tickets[i] = t;
                    return true;
                }
            }
            return false; // Cinema is full
        }

        public void PrintAllTickets()
        {
            foreach (var ticket in _tickets)
            {
                if (ticket != null)
                {
                    Console.WriteLine(ticket);
                }
            }
        }
        public void OpenCinema()
        {
            Console.WriteLine("=======================Cinema is now open==========");
            Console.WriteLine("The projector is on.");  
        }
        public void CloseCinema()
        {
            Console.WriteLine("===========Cinema is now closed============");
            Console.WriteLine("The projector is off.");

        }


        }
}

