using System.Data.Entity;

namespace KrojacApp.Models
{
    public class KrojaciContext : DbContext
    {
        // "name=KrojaciContext" govori programu da uzme podešavanja iz Web.config-a
        public KrojaciContext() : base("name=KrojaciContext")
        {
        }

        // Ovo omogućava C# kodu da čita i piše u tabelu Materijal
        public DbSet<Materijal> Materijali { get; set; }

        // Ovo omogućava C# kodu da čita i piše u tabelu Model
        public DbSet<Model> Modeli { get; set; }
    }
}