namespace Admitere_Facultate_Paw
{
    partial class FormAdaugaSpecializare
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
            this.txtDenumire = new System.Windows.Forms.TextBox();
            this.numBuget = new System.Windows.Forms.NumericUpDown();
            this.numTaxa = new System.Windows.Forms.NumericUpDown();
            this.btnSalveazaSpecializare = new System.Windows.Forms.Button();
            this.btnInapoi = new System.Windows.Forms.Button();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numBuget)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTaxa)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtDenumire
            // 
            this.txtDenumire.Location = new System.Drawing.Point(261, 50);
            this.txtDenumire.Name = "txtDenumire";
            this.txtDenumire.Size = new System.Drawing.Size(161, 27);
            this.txtDenumire.TabIndex = 0;
            // 
            // numBuget
            // 
            this.numBuget.Location = new System.Drawing.Point(261, 112);
            this.numBuget.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numBuget.Name = "numBuget";
            this.numBuget.Size = new System.Drawing.Size(161, 27);
            this.numBuget.TabIndex = 1;
            // 
            // numTaxa
            // 
            this.numTaxa.Location = new System.Drawing.Point(261, 180);
            this.numTaxa.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numTaxa.Name = "numTaxa";
            this.numTaxa.Size = new System.Drawing.Size(161, 27);
            this.numTaxa.TabIndex = 2;
            // 
            // btnSalveazaSpecializare
            // 
            this.btnSalveazaSpecializare.Location = new System.Drawing.Point(88, 258);
            this.btnSalveazaSpecializare.Name = "btnSalveazaSpecializare";
            this.btnSalveazaSpecializare.Size = new System.Drawing.Size(122, 43);
            this.btnSalveazaSpecializare.TabIndex = 3;
            this.btnSalveazaSpecializare.Text = "Salveaza";
            this.btnSalveazaSpecializare.UseVisualStyleBackColor = true;
            this.btnSalveazaSpecializare.Click += new System.EventHandler(this.btnSalveazaSpecializare_Click);
            // 
            // btnInapoi
            // 
            this.btnInapoi.Location = new System.Drawing.Point(261, 258);
            this.btnInapoi.Name = "btnInapoi";
            this.btnInapoi.Size = new System.Drawing.Size(122, 43);
            this.btnInapoi.TabIndex = 4;
            this.btnInapoi.Text = "Inapoi";
            this.btnInapoi.UseVisualStyleBackColor = true;
            this.btnInapoi.Click += new System.EventHandler(this.btnInapoi_Click);
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.btnInapoi);
            this.groupBox1.Controls.Add(this.txtDenumire);
            this.groupBox1.Controls.Add(this.numTaxa);
            this.groupBox1.Controls.Add(this.btnSalveazaSpecializare);
            this.groupBox1.Controls.Add(this.numBuget);
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(156, 52);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(484, 332);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Adaugati detaliile";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(58, 180);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 20);
            this.label3.TabIndex = 7;
            this.label3.Text = "Locuri la taxa";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(58, 112);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "Locuri la Buget";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(58, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 20);
            this.label1.TabIndex = 5;
            this.label1.Text = "Denumire";
            // 
            // FormAdaugaSpecializare
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormAdaugaSpecializare";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormAdaugaSpecializare";
            ((System.ComponentModel.ISupportInitialize)(this.numBuget)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTaxa)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtDenumire;
        private System.Windows.Forms.NumericUpDown numBuget;
        private System.Windows.Forms.NumericUpDown numTaxa;
        private System.Windows.Forms.Button btnSalveazaSpecializare;
        private System.Windows.Forms.Button btnInapoi;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}