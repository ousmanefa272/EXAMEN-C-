using System;
using System.Linq;
using System.Windows.Forms;
using Models;
using Services;  

namespace UI
{
    public partial class FormInscription : Form
    {
        private readonly GestionInscriptions _gestion = new();

        public FormInscription()
        {
            InitializeComponent();
            ChargerDonnées();
        }

        private void ChargerDonnées()
        {
            cmbEtudiant.DataSource = _gestion.ListerEtudiants();
            cmbEtudiant.DisplayMember = "Nom";
            cmbEtudiant.ValueMember = "Matricule";

            cmbClasse.DataSource = _gestion.ListerClasses();
            cmbClasse.DisplayMember = "Libelle";
            cmbClasse.ValueMember = "Code";

            cmbAnnee.DataSource = _gestion.ListerAnnees();
            cmbAnnee.DisplayMember = "Libelle";
            cmbAnnee.ValueMember = "Code";
        }

        private void btnInscrire_Click(object sender, EventArgs e)
        {
            _gestion.AjouterInscription(new Inscription
            {
                EtudiantMatricule = cmbEtudiant.SelectedValue.ToString()!,
                ClasseCode = cmbClasse.SelectedValue.ToString()!,
                AnneeCode = cmbAnnee.SelectedValue.ToString()!,
                Date = DateTime.Now,
                Montant = double.Parse(txtMontant.Text)
            });
            MessageBox.Show("Inscription ajoutée !");
        }

        private void btnLister_Click(object sender, EventArgs e)
        {
            var codeClasse = cmbClasse.SelectedValue.ToString()!;
            var codeAnnee = cmbAnnee.SelectedValue.ToString()!;

            var inscriptions = _gestion.ListerParClasseEtAnnee(codeClasse, codeAnnee);

            dataGridViewInscriptions.DataSource = inscriptions.Select(i => new
            {
                i.Etudiant.Nom,
                i.Etudiant.Prenom,
                Classe = i.Classe.Libelle,
                Annee = i.AnneeScolaire.Libelle,
                i.Date,
                i.Montant
            }).ToList();
        }
    }
}
