using oop_ass05;
using System;

namespace oop_ass05
{
    internal class Program
    {
        
        public static void ProcessTicket(Ticket t)
        {
            Console.WriteLine();
            Console.WriteLine("========== Process Single Ticket ==========");

            t.PrintTicket();
        }

        static void Main(string[] args)
        {
            Cinema cinema = new Cinema("Amir");

            cinema.OpenCinema();

            Ticket t1 = new StandardTicket(
                "Inception",
                120,
                "A-5");

            Ticket t2 = new VIPTicket(
                "Avengers",
                200,
                true);

            Ticket t3 = new IMAXTicket(
                "Dune",
                180,
                false);

            Console.WriteLine();
            Console.WriteLine("========== SetPrice Test ==========");

            t1.SetPrice(150);

            t1.SetPrice(100, 1.5m);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            Console.WriteLine();
            Console.WriteLine("========== Statistics ==========");
            Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");

            Console.WriteLine();
            Console.WriteLine($"Booking Ref 1: {BookingHelper.GenerateBookingReference()}");
            Console.WriteLine($"Booking Ref 2: {BookingHelper.GenerateBookingReference()}");

            ProcessTicket(t2);

            cinema.CloseCinema();

            Console.ReadKey();
        }
    }
}