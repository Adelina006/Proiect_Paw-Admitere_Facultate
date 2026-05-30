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
    public partial class FormAdaugaSpecializare : Form
    {
        private Specializare _specializare;

        
        public FormAdaugaSpecializare(Specializare s = null)
        {
            InitializeComponent();
            _specializare = s;

            if (_specializare != null)
            {
                this.Text = "Editează Specializarea";
                txtDenumire.Text = _specializare.Denumire;
                numBuget.Value = _specializare.LocuriBuget;
                numTaxa.Value = _specializare.LocuriTaxa;
            }
            else
            {
                this.Text = "Adaugă Specializare Nouă";
            }
        }

        private void btnSalveazaSpecializare_Click(object sender, EventArgs e)
        {
            try
            {
                SpecializareRepo repo = new SpecializareRepo();

                if (_specializare == null) 
                {
                    Specializare noua = new Specializare(0, txtDenumire.Text, (int)numBuget.Value, (int)numTaxa.Value);
                    repo.Add(noua);
                }
                else 
                {
                    _specializare.Denumire = txtDenumire.Text;
                    _specializare.LocuriBuget = (int)numBuget.Value;
                    _specializare.LocuriTaxa = (int)numTaxa.Value;
                    repo.Update(_specializare);
                }

                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
        }

        private void btnInapoi_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;

           
            this.Close();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }
    }
}
