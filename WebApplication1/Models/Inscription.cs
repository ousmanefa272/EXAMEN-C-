using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    public class Inscription
    {
        [Key]
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public double Montant { get; set; }

        public string EtudiantMatricule { get; set; } = "";
        [ForeignKey("EtudiantMatricule")]
        public Etudiant Etudiant { get; set; } = null!;

        public string ClasseCode { get; set; } = "";
        [ForeignKey("ClasseCode")]
        public Classe Classe { get; set; } = null!;

        public string AnneeCode { get; set; } = "";
        [ForeignKey("AnneeCode")]
        public AnneeScolaire AnneeScolaire { get; set; } = null!;
    }
}
