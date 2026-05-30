using Admitere_Facultate_Paw.Models;
using Admitere_Facultate_Paw.Repos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Admitere_Facultate_Paw
{
    public partial class FormCandidati2 : Form
    {
        public FormCandidati2()
        {
            InitializeComponent();
        }

        private void IncarcaDate()
        {
            dgvCandidati.DataSource = null;
            dgvCandidati.DataSource = new CandidatRepo().GetAll();
        }

        private void btnAdaugareCandidat_Click(object sender, EventArgs e)
        {
            FormEditCandidat frm = new FormEditCandidat();
            if (frm.ShowDialog() == DialogResult.OK) IncarcaDate();
        }

        private void btnEditareCandidat_Click(object sender, EventArgs e)
        {
            if (dgvCandidati.SelectedRows.Count > 0)
            {
                Candidat selectat = (Candidat)dgvCandidati.SelectedRows[0].DataBoundItem;
                FormEditCandidat frm = new FormEditCandidat(selectat);
                if (frm.ShowDialog() == DialogResult.OK) IncarcaDate();
            }
        }

        private void btnInapoi_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnStergere_Click(object sender, EventArgs e)
        {
            if (dgvCandidati.SelectedRows.Count > 0)
            {
               
                Candidat selectat = (Candidat)dgvCandidati.SelectedRows[0].DataBoundItem;

                
                string mesaj = $"Sigur vrei să ștergi candidatul {selectat.Nume} {selectat.Prenume}?\n" +
                               "Toate dosarele lui vor fi șterse automat din baza de date.";

                if (MessageBox.Show(mesaj, "Confirmare Ștergere",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                       
                        CandidatRepo repo = new CandidatRepo();
                        repo.Delete(selectat.Id);

                       
                        MessageBox.Show("Candidatul și dosarele sale au fost șterse!");
                        IncarcaDate();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Eroare la ștergere: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Te rog să selectezi un rând întreg din tabel!");
            }
        
    }

        private void FormCandidati2_Load(object sender, EventArgs e)
        {
            IncarcaDate();
        }

        private void txtCautaDupaNume_TextChanged(object sender, EventArgs e)
        {
            string textCautat = txtCautaDupaNume.Text.Trim().ToLower();

           
            CandidatRepo repo = new CandidatRepo();
            List<Candidat> listaCompleta = repo.GetAll();

           
            var listaFiltrata = listaCompleta.Where(c =>
                c.Nume.ToLower().Contains(textCautat) ||
                c.Prenume.ToLower().Contains(textCautat)
            ).ToList();

           
            dgvCandidati.DataSource = null;
            dgvCandidati.DataSource = listaFiltrata;
        }
    }
}
