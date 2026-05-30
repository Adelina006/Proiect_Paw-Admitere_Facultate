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
    public partial class FormMeniuPrincipal2 : Form
    {
        public FormMeniuPrincipal2()
        {
            InitializeComponent();
        }

        private void btnSpecializari_Click(object sender, EventArgs e)
        {
            FormSpecializari2 frm = new FormSpecializari2(); 
            frm.ShowDialog();
        }

        private void btnCandidati_Click(object sender, EventArgs e)
        {
            FormCandidati2 frm = new FormCandidati2();
            frm.ShowDialog();
        }

        private void btnDosare_Click(object sender, EventArgs e)
        {
            FormDosare2 frm = new FormDosare2();
            frm.ShowDialog();
        }

        private void FormMeniuPrincipal2_Load(object sender, EventArgs e)
        {

        }

        private void btnDetalii_Click(object sender, EventArgs e)
        {
            FormAfisareIntegrala frm = new FormAfisareIntegrala();
            frm.ShowDialog();
        }
    }
}
