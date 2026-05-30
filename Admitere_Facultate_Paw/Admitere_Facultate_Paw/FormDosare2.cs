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
    public partial class FormDosare2 : Form
    {
        public FormDosare2()
        {
            InitializeComponent();

            List<string> optiuniStatus = new List<string> { "Toate" };
            optiuniStatus.AddRange(Enum.GetNames(typeof(StatusDosar)));
            cmbStatus.DataSource = optiuniStatus;

            var repoSpec = new SpecializareRepo();
            var listaDinDB = repoSpec.GetAll();

           
            var sursaCombo = new List<object>();
            sursaCombo.Add(new { Id = -1, Denumire = "Toate" });

            foreach (var s in listaDinDB)
            {
                sursaCombo.Add(new { Id = s.Id, Denumire = s.Denumire });
            }

            cmbSpecializare.DisplayMember = "Denumire";
            cmbSpecializare.ValueMember = "Id";
            cmbSpecializare.DataSource = sursaCombo;

            IncarcaDate();
        }

        private void IncarcaDate()
        {
            dgvDosare.DataSource = null;
            dgvDosare.DataSource = new DosarRepo().GetAll();
        }

        private void FormDosare2_Load(object sender, EventArgs e)
        {
            IncarcaDate();
        }

        private void btnAdaugaDosar_Click(object sender, EventArgs e)
        {
            FormEditDosar frm = new FormEditDosar(); 
            if (frm.ShowDialog() == DialogResult.OK) IncarcaDate();
        }

        private void btnEditeazaDosar_Click(object sender, EventArgs e)
        {
            if (dgvDosare.SelectedRows.Count > 0)
            {
                Dosar selectat = (Dosar)dgvDosare.SelectedRows[0].DataBoundItem;
                FormEditDosar frm = new FormEditDosar(selectat);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    IncarcaDate(); 
                }
            }
        }

        private void btnStergeDosar_Click(object sender, EventArgs e)
        {
            if (dgvDosare.SelectedRows.Count > 0)
            {
               
                DialogResult confirmare = MessageBox.Show(
                    "Sigur doriți să ștergeți acest dosar?",
                    "Confirmare Ștergere",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmare == DialogResult.Yes)
                {
                    try
                    {
                       
                        Dosar selectat = (Dosar)dgvDosare.SelectedRows[0].DataBoundItem;

                     
                        DosarRepo repo = new DosarRepo();
                        repo.Delete(selectat.Id);

                        
                        MessageBox.Show("Dosarul a fost șters!");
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
                MessageBox.Show("Te rog să selectezi un rând întreg din tabel pentru a șterge!");
            }
        }

        private void btnInapoi_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvDosare_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvDosare.Columns[e.ColumnIndex].Name == "Status")
            {
                if (e.Value != null)
                {
                   
                    StatusDosar status = (StatusDosar)e.Value;

                    switch (status)
                    {
                        case StatusDosar.AdmisBuget:
                            dgvDosare.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                            break;
                        case StatusDosar.AdmisTaxa:
                            dgvDosare.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Orange;
                            break;
                        case StatusDosar.Respins:
                            dgvDosare.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightCoral; 
                            break;
                        case StatusDosar.InAsteptare:
                            dgvDosare.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                            break;
                    }
                }
            }
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicaFiltre();
        }


        private void AplicaFiltre()
        {
            if (cmbStatus.DataSource == null || cmbSpecializare.DataSource == null) return;

            DosarRepo repo = new DosarRepo();
            var toateDosarele = repo.GetAll();

            
            string statusSel = cmbStatus.SelectedItem.ToString();
            if (cmbSpecializare.SelectedValue == null) return;

            int idSpecSel = Convert.ToInt32(cmbSpecializare.SelectedValue);
           
            var rezultat = toateDosarele.AsEnumerable();

            
            if (statusSel != "Toate")
            {
                StatusDosar st = (StatusDosar)Enum.Parse(typeof(StatusDosar), statusSel);
                rezultat = rezultat.Where(d => d.Status == st);
            }

            
            if (idSpecSel != -1)
            {
                rezultat = rezultat.Where(d => d.IdSpecializare == idSpecSel);
            }

           
            dgvDosare.DataSource = null;
            dgvDosare.DataSource = rezultat.ToList();
        }

        private void cmbSpecializare_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicaFiltre();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
