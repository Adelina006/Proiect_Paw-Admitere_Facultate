namespace Admitere_Facultate_Paw
{
    partial class FormSpecializari2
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
            this.dgvSpecializari = new System.Windows.Forms.DataGridView();
            this.btnAdaugaSpecializare = new System.Windows.Forms.Button();
            this.btnInapoi = new System.Windows.Forms.Button();
            this.btnEditeaza = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpecializari)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvSpecializari
            // 
            this.dgvSpecializari.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSpecializari.BackgroundColor = System.Drawing.Color.White;
            this.dgvSpecializari.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSpecializari.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvSpecializari.Location = new System.Drawing.Point(0, 0);
            this.dgvSpecializari.MultiSelect = false;
            this.dgvSpecializari.Name = "dgvSpecializari";
            this.dgvSpecializari.ReadOnly = true;
            this.dgvSpecializari.RowHeadersWidth = 51;
            this.dgvSpecializari.RowTemplate.Height = 24;
            this.dgvSpecializari.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSpecializari.Size = new System.Drawing.Size(800, 198);
            this.dgvSpecializari.TabIndex = 0;
            // 
            // btnAdaugaSpecializare
            // 
            this.btnAdaugaSpecializare.Location = new System.Drawing.Point(168, 27);
            this.btnAdaugaSpecializare.Name = "btnAdaugaSpecializare";
            this.btnAdaugaSpecializare.Size = new System.Drawing.Size(109, 46);
            this.btnAdaugaSpecializare.TabIndex = 2;
            this.btnAdaugaSpecializare.Text = "Adauga ";
            this.btnAdaugaSpecializare.UseVisualStyleBackColor = true;
            this.btnAdaugaSpecializare.Click += new System.EventHandler(this.btnAdaugaSpecializare_Click);
            // 
            // btnInapoi
            // 
            this.btnInapoi.Location = new System.Drawing.Point(339, 89);
            this.btnInapoi.Name = "btnInapoi";
            this.btnInapoi.Size = new System.Drawing.Size(109, 46);
            this.btnInapoi.TabIndex = 5;
            this.btnInapoi.Text = "Inapoi";
            this.btnInapoi.UseVisualStyleBackColor = true;
            this.btnInapoi.Click += new System.EventHandler(this.btnInapoi_Click);
            // 
            // btnEditeaza
            // 
            this.btnEditeaza.Location = new System.Drawing.Point(519, 27);
            this.btnEditeaza.Name = "btnEditeaza";
            this.btnEditeaza.Size = new System.Drawing.Size(109, 46);
            this.btnEditeaza.TabIndex = 6;
            this.btnEditeaza.Text = "Editeaza";
            this.btnEditeaza.UseVisualStyleBackColor = true;
            this.btnEditeaza.Click += new System.EventHandler(this.btnEditeaza_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnAdaugaSpecializare);
            this.groupBox1.Controls.Add(this.btnEditeaza);
            this.groupBox1.Controls.Add(this.btnInapoi);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox1.Font = new System.Drawing.Font("Stencil", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(0, 309);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(800, 141);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            // 
            // FormSpecializari2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgvSpecializari);
            this.Name = "FormSpecializari2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " ";
            this.Load += new System.EventHandler(this.FormSpecializari2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpecializari)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSpecializari;
        private System.Windows.Forms.Button btnAdaugaSpecializare;
        private System.Windows.Forms.Button btnInapoi;
        private System.Windows.Forms.Button btnEditeaza;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}