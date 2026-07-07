using oop_ass05;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_ass05
{
    public static class TicketProcessor
    {
        public static void ProcessTicket(Ticket t)
        {
            
            Console.WriteLine("========== Process Single Ticket ==========");
            t.PrintTicket();
        }
    }
}
