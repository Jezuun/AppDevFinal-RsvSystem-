using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace RsvApplication
{
    public class Reservation
    {
        public int Id { get; set; }
        public string GuestName { get; set; }
        public string Phone { get; set; }
        public DateTime Start { get; set; }
        public int PartySize { get; set; }
        public int TableNumber { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
    }
}
