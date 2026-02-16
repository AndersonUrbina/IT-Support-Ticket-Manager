using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT_Support_Ticket_Manager
{
    public class TicketManager
    {
        //List to hold collection of tickets
        private readonly List<Ticket> _tickets = new();

        //Void to add tickets
        public void AddTicket(Ticket t)
        {
            //Validate Null
            if (t == null) throw new ArgumentNullException(nameof(t), "Ticket cannot be null.");
            //Validate Duplicates
            if (FindTicket(t.Id) is not null)
                throw new InvalidOperationException($"A ticket with ID '{t.Id}' already exists.");
            _tickets.Add(t);
        }

        //Bool to remove tickets
        public bool RemoveTicket(string id)
        {
            var t = FindTicket(id);
            if (t is null) return false;
            _tickets.Remove(t);
                return true;
        }

        //Ticket method to find tickets
        public Ticket FindTicket(string id)
        {
            foreach (var t in  _tickets)
                if (String.Equals(t.Id, id, StringComparison.OrdinalIgnoreCase))
                    return t;
            return null;
        }

        //Void to display all tickets
        public void DisplayAllTickets() 
        {
            if (_tickets.Count == 0)
            {
                Console.WriteLine("No tickets to found.");
                return;
            }
            Console.WriteLine("\n--- Ticket List ---");
            foreach (var t in _tickets)
                Console.WriteLine(t.GetSummary());
        }

        //Int method to get a count of tickets
        public int GetOpenCount()
        {
            int count = 0;
            foreach (var t in _tickets)
                if (!string.Equals(t.Status, "Closed", StringComparison.OrdinalIgnoreCase))
                    count++;
            return count;
        }

        // ------------------------ CSV Persistence ------------------------
        //Header: Id,Description,Priority,Status,DateCreated

        //Saeve ticket Void Method

        //Load Tickets void Method

        // ------------------------ Minimal CSV Helpers -----------------------
        //String Method to Escaping

        //List Methos to Parse CSV file
        private static List<String> CsvParse(string line)
        {
            var result = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;


            result.Add(sb.ToString());
            return result;
        }

    }
}
