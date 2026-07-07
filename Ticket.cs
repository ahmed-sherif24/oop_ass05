using System;

namespace oop_ass05
{
    public class Ticket
    {
        private static int counter = 0;

        private decimal price;

        public int TicketId { get; }

        public string MovieName { get; set; }

        public decimal Price
        {
            get { return price; }
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public decimal PriceAfterTax
        {
            get
            {
                return Price + (Price * 0.14m);
            }
        }

        public Ticket(string movieName, decimal price)
        {
            MovieName = movieName;
            Price = price;

            counter++;
            TicketId = counter;
        }

        public static int GetTotalTickets()
        {
            return counter;
        }

        // Method Overloading
        public void SetPrice(decimal price)
        {
            Price = price;
            Console.WriteLine($"Setting price directly: {Price}");
        }

        public void SetPrice(decimal basePrice, decimal multiplier)
        {
            Price = basePrice * multiplier;
            Console.WriteLine($"Setting price with multiplier: {basePrice} x {multiplier} = {Price}");
        }

        // Virtual Method (Polymorphism)
        public virtual void PrintTicket()
        {
            Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP");
        }
    }
}