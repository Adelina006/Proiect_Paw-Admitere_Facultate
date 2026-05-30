namespace Admitere_Facultate_Paw
{
    partial class FormCandidati2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvCandidati = new System.Windows.Forms.DataGridView();
            this.btnAdaugareCandidat = new System.Windows.Forms.Button();
            this.btnEditareCandidat = new System.Windows.Forms.Button();
            this.btnInapoi = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnStergere = new System.Windows.Forms.Button();
            this.txtCautaDupaNume = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCandidati)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvCandidati
            // 
            this.dgvCandidati.BackgroundColor = System.Drawing.Color.White;
            this.dgvCandidati.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCandidati.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvCandidati.Location = new System.Drawing.Point(0, 0);
            this.dgvCandidati.MultiSelect = false;
            this.dgvCandidati.Name = "dgvCandidati";
            this.dgvCandidati.ReadOnly = true;
            this.dgvCandidati.RowHeadersWidth = 51;
            this.dgvCandidati.RowTemplate.Height = 24;
            this.dgvCandidati.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCandidati.Size = new System.Drawing.Size(800, 210);
            this.dgvCandidati.TabIndex = 0;
            // 
            // btnAdaugareCandidat
            // 
            this.btnAdaugareCandidat.Location = new System.Drawing.Point(83, 27);
            this.btnAdaugareCandidat.Name = "btnAdaugareCandidat";
            this.btnAdaugareCandidat.Size = new System.Drawing.Size(123, 34);
            this.btnAdaugareCandidat.TabIndex = 2;
            this.btnAdaugareCandidat.Text = "Adaugare";
            this.btnAdaugareCandidat.UseVisualStyleBackColor = true;
            this.btnAdaugareCandidat.Click += new System.EventHandler(this.btnAdaugareCandidat_Click);
            // 
            // btnEditareCandidat
            // 
            this.btnEditareCandidat.Location = new System.Drawing.Point(321, 27);
            this.btnEditareCandidat.Name = "btnEditareCandidat";
            this.btnEditareCandidat.Size = new System.Drawing.Size(123, 34);
            this.btnEditareCandidat.TabIndex = 3;
            this.btnEditareCandidat.Text = "Editare";
            this.btnEditareCandidat.UseVisualStyleBackColor = true;
            this.btnEditareCandidat.Click += new System.EventHandler(this.btnEditareCandidat_Click);
            // 
            // btnInapoi
            // 
            this.btnInapoi.Location = new System.Drawing.Point(321, 78);
            this.btnInapoi.Name = "btnInapoi";
            this.btnInapoi.Size = new System.Drawing.Size(123, 34);
            this.btnInapoi.TabIndex = 4;
            this.btnInapoi.Text = "Inapoi";
            this.btnInapoi.UseVisualStyleBackColor = true;
            this.btnInapoi.Click += new System.EventHandler(this.btnInapoi_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnStergere);
            this.groupBox1.Controls.Add(this.btnAdaugareCandidat);
            this.groupBox1.Controls.Add(this.btnInapoi);
            this.groupBox1.Controls.Add(this.btnEditareCandidat);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox1.Font = new System.Drawing.Font("Stencil", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(0, 326);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(800, 124);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            // 
            // btnStergere
            // 
            this.btnStergere.Location = new System.Drawing.Point(565, 27);
            this.btnStergere.Name = "btnStergere";
            this.btnStergere.Size = new System.Drawing.Size(123, 34);
            this.btnStergere.TabIndex = 5;
            this.btnStergere.Text = "Stergere";
            this.btnStergere.UseVisualStyleBackColor = true;
            this.btnStergere.Click += new System.EventHandler(this.btnStergere_Click);
            // 
            // txtCautaDupaNume
            // 
            this.txtCautaDupaNume.Location = new System.Drawing.Point(57, 63);
            this.txtCautaDupaNume.Name = "txtCautaDupaNume";
            this.txtCautaDupaNume.Size = new System.Drawing.Size(100, 27);
            this.txtCautaDupaNume.TabIndex = 6;
            this.txtCautaDupaNume.TextChanged += new System.EventHandler(this.txtCautaDupaNume_TextChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.txtCautaDupaNume);
            this.groupBox2.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(287, 230);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 97);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Filtreaza dupa";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(71, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 19);
            this.label1.TabIndex = 7;
            this.label1.Text = "Prenume";
            // 
            // FormCandidati2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgvCandidati);
            this.Name = "FormCandidati2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormCandidati2";
            this.Load += new System.EventHandler(this.FormCandidati2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCandidati)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvCandidati;
        private System.Windows.Forms.Button btnAdaugareCandidat;
        private System.Windows.Forms.Button btnEditareCandidat;
        private System.Windows.Forms.Button btnInapoi;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnStergere;
        private System.Windows.Forms.TextBox txtCautaDupaNume;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label1;
    }
}