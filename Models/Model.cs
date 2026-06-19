using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KrojacApp.Models
{
    [Table("Model")] // Povezuje klasu sa tabelom dbo.Model iz baze
    public class Model
    {
        [Key] // Primarni ključ
        public int id { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }
        public string Pol { get; set; }
    }
}