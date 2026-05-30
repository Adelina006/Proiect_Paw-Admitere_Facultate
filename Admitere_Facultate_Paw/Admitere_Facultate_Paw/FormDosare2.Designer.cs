namespace Admitere_Facultate_Paw
{
    partial class FormDosare2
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
            this.dgvDosare = new System.Windows.Forms.DataGridView();
            this.btnAdaugaDosar = new System.Windows.Forms.Button();
            this.btnEditeazaDosar = new System.Windows.Forms.Button();
            this.btnStergeDosar = new System.Windows.Forms.Button();
            this.btnInapoi = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.cmbSpecializare = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDosare)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvDosare
            // 
            this.dgvDosare.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dgvDosare.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDosare.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvDosare.Location = new System.Drawing.Point(0, 0);
            this.dgvDosare.MultiSelect = false;
            this.dgvDosare.Name = "dgvDosare";
            this.dgvDosare.ReadOnly = true;
            this.dgvDosare.RowHeadersWidth = 51;
            this.dgvDosare.RowTemplate.Height = 24;
            this.dgvDosare.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDosare.Size = new System.Drawing.Size(700, 188);
            this.dgvDosare.TabIndex = 0;
            this.dgvDosare.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvDosare_CellFormatting);
            // 
            // btnAdaugaDosar
            // 
            this.btnAdaugaDosar.BackColor = System.Drawing.Color.White;
            this.btnAdaugaDosar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAdaugaDosar.Location = new System.Drawing.Point(70, 27);
            this.btnAdaugaDosar.Name = "btnAdaugaDosar";
            this.btnAdaugaDosar.Size = new System.Drawing.Size(131, 40);
            this.btnAdaugaDosar.TabIndex = 1;
            this.btnAdaugaDosar.Text = "Adauga ";
            this.btnAdaugaDosar.UseVisualStyleBackColor = false;
            this.btnAdaugaDosar.Click += new System.EventHandler(this.btnAdaugaDosar_Click);
            // 
            // btnEditeazaDosar
            // 
            this.btnEditeazaDosar.BackColor = System.Drawing.Color.White;
            this.btnEditeazaDosar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEditeazaDosar.Location = new System.Drawing.Point(305, 27);
            this.btnEditeazaDosar.Name = "btnEditeazaDosar";
            this.btnEditeazaDosar.Size = new System.Drawing.Size(131, 40);
            this.btnEditeazaDosar.TabIndex = 2;
            this.btnEditeazaDosar.Text = "Editeaza ";
            this.btnEditeazaDosar.UseVisualStyleBackColor = false;
            this.btnEditeazaDosar.Click += new System.EventHandler(this.btnEditeazaDosar_Click);
            // 
            // btnStergeDosar
            // 
            this.btnStergeDosar.BackColor = System.Drawing.Color.White;
            this.btnStergeDosar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnStergeDosar.Location = new System.Drawing.Point(531, 27);
            this.btnStergeDosar.Name = "btnStergeDosar";
            this.btnStergeDosar.Size = new System.Drawing.Size(131, 40);
            this.btnStergeDosar.TabIndex = 3;
            this.btnStergeDosar.Text = "Sterge ";
            this.btnStergeDosar.UseVisualStyleBackColor = false;
            this.btnStergeDosar.Click += new System.EventHandler(this.btnStergeDosar_Click);
            // 
            // btnInapoi
            // 
            this.btnInapoi.BackColor = System.Drawing.Color.White;
            this.btnInapoi.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnInapoi.Location = new System.Drawing.Point(305, 75);
            this.btnInapoi.Name = "btnInapoi";
            this.btnInapoi.Size = new System.Drawing.Size(131, 40);
            this.btnInapoi.TabIndex = 4;
            this.btnInapoi.Text = "Inapoi";
            this.btnInapoi.UseVisualStyleBackColor = false;
            this.btnInapoi.Click += new System.EventHandler(this.btnInapoi_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnAdaugaDosar);
            this.groupBox1.Controls.Add(this.btnInapoi);
            this.groupBox1.Controls.Add(this.btnStergeDosar);
            this.groupBox1.Controls.Add(this.btnEditeazaDosar);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox1.Font = new System.Drawing.Font("Stencil", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(0, 301);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(700, 121);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            // 
            // cmbStatus
            // 
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(259, 54);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(121, 27);
            this.cmbStatus.TabIndex = 6;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // cmbSpecializare
            // 
            this.cmbSpecializare.FormattingEnabled = true;
            this.cmbSpecializare.Location = new System.Drawing.Point(56, 54);
            this.cmbSpecializare.Name = "cmbSpecializare";
            this.cmbSpecializare.Size = new System.Drawing.Size(121, 27);
            this.cmbSpecializare.TabIndex = 7;
            this.cmbSpecializare.SelectedIndexChanged += new System.EventHandler(this.cmbSpecializare_SelectedIndexChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.cmbSpecializare);
            this.groupBox2.Controls.Add(this.cmbStatus);
            this.groupBox2.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(112, 199);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(448, 96);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Filtreaza dupa";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(67, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 19);
            this.label1.TabIndex = 8;
            this.label1.Text = "Specializare";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(288, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 19);
            this.label2.TabIndex = 9;
            this.label2.Text = "Status";
            // 
            // FormDosare2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(700, 422);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgvDosare);
            this.Font = new System.Drawing.Font("Times New Roman", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FormDosare2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormDosare2";
            this.Load += new System.EventHandler(this.FormDosare2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDosare)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDosare;
        private System.Windows.Forms.Button btnAdaugaDosar;
        private System.Windows.Forms.Button btnEditeazaDosar;
        private System.Windows.Forms.Button btnStergeDosar;
        private System.Windows.Forms.Button btnInapoi;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.ComboBox cmbSpecializare;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}