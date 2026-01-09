using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore; 
using Data;                           
using Models;                         

namespace Services
{
    public class GestionInscriptions
    {
        private readonly EcoleContext _context;

        public GestionInscriptions()
        {
            _context = new EcoleContext();
            _context.Database.EnsureCreated();
        }

        public void AjouterInscription(Inscription inscription)
        {
            _context.Inscriptions.Add(inscription);
            _context.SaveChanges();
        }

        public List<Inscription> ListerParClasseEtAnnee(string codeClasse, string codeAnnee)
        {
            return _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnneeScolaire)
                .Where(i => i.ClasseCode == codeClasse && i.AnneeCode == codeAnnee)
                .ToList();
        }

        public List<Etudiant> ListerEtudiants() => _context.Etudiants.ToList();
        public List<Classe> ListerClasses() => _context.Classes.ToList();
        public List<AnneeScolaire> ListerAnnees() => _context.AnneesScolaires.ToList();
    }
}
