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
    public partial class FormEditDosar : Form
    {
        private Dosar _dosarCurent;

       
        public FormEditDosar(Dosar d = null)
        {
            InitializeComponent();
            _dosarCurent = d;
            IncarcaCombo(); 
            cmbStatus.DataSource = Enum.GetValues(typeof(StatusDosar));

            if (_dosarCurent != null) 
            {
                this.Text = "Editare Dosar";
                txtMedie.Text = _dosarCurent.MedieConcurs.ToString();
                dtpData.Value = _dosarCurent.DataInscrierii; 
                cmbStatus.SelectedIndex = (int)_dosarCurent.Status;

               
                cmbCandidat.SelectedValue = _dosarCurent.IdCandidat;
                cmbSpecializare.SelectedValue = _dosarCurent.IdSpecializare;
            }
        }

        private void IncarcaCombo()
        {
            
            var cand = new CandidatRepo().GetAll();
            cmbCandidat.DataSource = cand;
            cmbCandidat.DisplayMember = "NumeComplet"; 
            cmbCandidat.ValueMember = "Id";

            var spec = new SpecializareRepo().GetAll();
            cmbSpecializare.DataSource = spec;
            cmbSpecializare.DisplayMember = "Denumire";
            cmbSpecializare.ValueMember = "Id";
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {

            try
            {
                int idC = (int)cmbCandidat.SelectedValue;
                int idS = (int)cmbSpecializare.SelectedValue;
                double medie = double.Parse(txtMedie.Text);
                DateTime data = dtpData.Value; 
                StatusDosar status = (StatusDosar)cmbStatus.SelectedIndex;

                DosarRepo repo = new DosarRepo();

                if (_dosarCurent == null)
                {
                    repo.Add(new Dosar(0, idC, idS, medie, data, status));
                }
                else
                {
                    _dosarCurent.IdCandidat = idC;
                    _dosarCurent.IdSpecializare = idS;
                    _dosarCurent.MedieConcurs = medie;
                    _dosarCurent.DataInscrierii = data;
                    _dosarCurent.Status = status;
                    repo.Update(_dosarCurent);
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
    }
    }

