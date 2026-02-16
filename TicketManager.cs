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

        //Int method to get a count of tickets

        // ------------------------ CSV Persistence ------------------------
    }
}
