using System;

namespace KrojacApp.Models
{
    public class Zahtjev
    {
        public int id { get; set; }
        public int idMaterijala { get; set; }
        public int idModela { get; set; }
        public DateTime? Datum { get; set; }
    }
}