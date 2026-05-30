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
    public partial class FormAfisareIntegrala : Form
    {
        public FormAfisareIntegrala()
        {

            InitializeComponent();

           
            List<string> optiuniStatus = new List<string> { "Toate" };
            optiuniStatus.AddRange(Enum.GetNames(typeof(StatusDosar)));
            cmbStatus.DataSource = optiuniStatus;

           
            var specRepo = new SpecializareRepo();
            var optiuniSpec = new List<object> { new { Id = -1, Denumire = "Toate" } };
            foreach (var s in specRepo.GetAll())
            {
                optiuniSpec.Add(new { Id = s.Id, Denumire = s.Denumire });
            }
            cmbSpecializare.DisplayMember = "Denumire";
            cmbSpecializare.ValueMember = "Id";
            cmbSpecializare.DataSource = optiuniSpec;

            
            AplicaFiltre();
        }

        private void AplicaFiltre()
        {
           
            if (cmbStatus.SelectedItem == null || cmbSpecializare.SelectedValue == null) return;

            AfisareRepo repo = new AfisareRepo();
            List<AfisareIntegrala> toate = repo.GetAfisareIntegrala();

            
            string statusSel = cmbStatus.SelectedItem.ToString();
            int idSpecSel = Convert.ToInt32(cmbSpecializare.SelectedValue);
            string numeCautat = txtNume.Text.Trim().ToLower();

            
            var rezultat = toate.AsEnumerable();

            
            if (!string.IsNullOrEmpty(numeCautat))
            {
                rezultat = rezultat.Where(r =>
                    r.Nume.ToLower().Contains(numeCautat) ||
                    r.Prenume.ToLower().Contains(numeCautat));
            }

            
            if (statusSel != "Toate")
            {
                rezultat = rezultat.Where(r => r.Status == statusSel);
            }

            
            if (idSpecSel != -1)
            {
                rezultat = rezultat.Where(r => r.IdSpecializare == idSpecSel);
            }

            
            dgvRezultate.DataSource = null;
            dgvRezultate.DataSource = rezultat.ToList();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicaFiltre();
        }

        private void txtNume_TextChanged(object sender, EventArgs e)
        {
            AplicaFiltre();
        }

        private void cmbSpecializare_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicaFiltre();
        }

        private void dgvRezultate_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvRezultate_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvRezultate.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                DataGridViewRow row = dgvRezultate.Rows[e.RowIndex];

                if (status == "AdmisBuget")
                {
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                }
                else if (status == "AdmisTaxa")
                {
                    row.DefaultCellStyle.BackColor = Color.Orange;
                }
                else if (status == "Respins")
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                }
                else
                {
                   
                    row.DefaultCellStyle.BackColor = Color.White;
                }
            }
        }

        private void btnInapoi_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormAfisareIntegrala_Load(object sender, EventArgs e)
        {

        }
    }
}
