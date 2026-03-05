using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_9_OOP03
{
    internal class Ticket
    {
        private string MovieName;
        private decimal _price;
        private static int _ticketid=1;
        public int Ticketid
        {
            get { return   _ticketid++; }
        }
        public decimal Price
        {
            get
            { return _price; }

            set
            {
                if (value > 0)
                { _price = value; }
                else
                { Console.WriteLine("please int postive number "); }
            }
        }
        // add constructor
        public Ticket(string movieName, decimal price)
        {
            MovieName = movieName;
            Price = price;
        }

        // PriceAfterTax
        public decimal PriceAfterTax()
        {
            return Price +(Price*0.14m); // Assuming a tax rate of 14%
        }

        public override string ToString()
        {
            return $"Ticket ID: {Ticketid}, Movie Name: {MovieName}, Price: {Price:C}, Price After Tax: {PriceAfterTax():C}";
        }   
         static int GetTotalTickets()
        {
                        return _ticketid;
        }





        }
    }

