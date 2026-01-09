using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class AnneeScolaire
    {
        [Key]
        public string Code { get; set; } = "";
        public string Libelle { get; set; } = "";
        public List<Inscription> Inscriptions { get; set; } = new();
    }
}
