using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Etudiant
    {
        [Key]
        public string Matricule { get; set; } = "";
        public string Nom { get; set; } = "";
        public string Prenom { get; set; } = "";

        public List<Inscription> Inscriptions { get; set; } = new();
    }
}
