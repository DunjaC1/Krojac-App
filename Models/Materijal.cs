using KrojacApp.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KrojacApp.Models
{
    [Table("Materijal")] // Govori kodu da se tabela u SSMS-u zove tačno ovako
    public class Materijal
    {
        [Key] // Označava da je ovo glavni ID ključ
        public int id { get; set; }
        public string Naziv { get; set; }
        public string OpisSastava { get; set; }
        public string Boja { get; set; }
    }
}