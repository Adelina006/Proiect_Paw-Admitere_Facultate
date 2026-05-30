using Admitere_Facultate_Paw.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Admitere_Facultate_Paw.Models;
using Admitere_Facultate_Paw.Repos;

namespace Admitere_Facultate_Paw
{
    public partial class FormEditCandidat : Form
    {
        private Candidat _candidat;
        public FormEditCandidat(Candidat c = null)
        {
            InitializeComponent();
            _candidat = c;

            if (_candidat != null) 
            {
                this.Text = "Editează Candidat";
                txtNume.Text = _candidat.Nume;
                txtPrenume.Text = _candidat.Prenume;
                txtEmail.Text = _candidat.Email;
            }
            else 
            {
                this.Text = "Adaugă Candidat";
            }
        }

        private void btnSalveazaCandidat_Click(object sender, EventArgs e)
        {
            try
            {
                CandidatRepo repo = new CandidatRepo();

                if (_candidat == null) 
                {
                    Candidat nou = new Candidat(0, txtNume.Text, txtPrenume.Text, txtEmail.Text);
                    repo.Add(nou);
                }
                else 
                {
                    _candidat.Nume = txtNume.Text;
                    _candidat.Prenume = txtPrenume.Text;
                    _candidat.Email = txtEmail.Text;
                    repo.Update(_candidat);
                }

                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnInapoi_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;

            
            this.Close();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
