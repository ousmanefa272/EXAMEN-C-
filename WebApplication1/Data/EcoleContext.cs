using Microsoft.EntityFrameworkCore;  
using Models;                          

namespace Data
{
    public class EcoleContext : DbContext
    {
        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Classe> Classes { get; set; }
        public DbSet<AnneeScolaire> AnneesScolaires { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseOdbc(
                "Driver={Microsoft Access Driver (*.mdb, *.accdb)};Dbq=C:\\chemin\\ecole.accdb;"
            );
        }
    }
}
