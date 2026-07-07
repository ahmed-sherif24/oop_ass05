using oop_ass05;
using System;

namespace oop_ass05
{
    public class Cinema
    {
        public string CinemaName { get; set; }

        // Composition
        private readonly Projector projector = new Projector();

        private Ticket[] tickets = new Ticket[20];

        public Cinema(string cinemaName)
        {
            CinemaName = cinemaName;
        }

        public bool AddTicket(Ticket ticket)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = ticket;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllTickets()
        {
            Console.WriteLine();
            Console.WriteLine("========== All Tickets ==========");

            foreach (Ticket ticket in tickets)
            {
                if (ticket != null)
                {
                    ticket.PrintTicket();   // Polymorphism
                }
            }
        }

        public void OpenCinema()
        {
            Console.WriteLine("========== Cinema Opened ==========");
            projector.Start();
        }

        public void CloseCinema()
        {
            projector.Stop();
        }
    }
}