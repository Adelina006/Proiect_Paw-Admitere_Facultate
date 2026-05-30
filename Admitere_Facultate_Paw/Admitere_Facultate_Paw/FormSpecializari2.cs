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
    public partial class FormSpecializari2 : Form
    {
        public FormSpecializari2()
        {
            InitializeComponent();
        }

        private void FormSpecializari_Load(object sender, EventArgs e)
        {

        }

        private void btnAdaugaSpecializare_Click(object sender, EventArgs e)
        {
            FormAdaugaSpecializare frm = new FormAdaugaSpecializare(); 
            if (frm.ShowDialog() == DialogResult.OK)
            {
                IncarcaDate(); 
            }
        }


        private void IncarcaDate()
        {
            try
            {
                SpecializareRepo repo = new SpecializareRepo();
                List<Specializare> date = repo.GetAll();

                
                dgvSpecializari.DataSource = null; 
                dgvSpecializari.DataSource = date;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la încărcarea datelor: " + ex.Message);
            }
        }

        private void FormSpecializari2_Load(object sender, EventArgs e)
        {
            IncarcaDate();
        }

        private void btnInapoi_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEditeaza_Click(object sender, EventArgs e)
        {
            if (dgvSpecializari.SelectedRows.Count > 0)
            {
                
                Specializare selectata = (Specializare)dgvSpecializari.SelectedRows[0].DataBoundItem;

                FormAdaugaSpecializare frm = new FormAdaugaSpecializare(selectata);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    IncarcaDate(); 
                }
            }
            else
            {
                MessageBox.Show("Selectează o specializare din listă!");
            }
        }
    }
}
