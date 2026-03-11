namespace CatalogC_
{
    partial class FormNote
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cmbStudenti = new System.Windows.Forms.ComboBox();
            this.cmbDiscipline = new System.Windows.Forms.ComboBox();
            this.txtNota = new System.Windows.Forms.TextBox();
            this.dtpData = new System.Windows.Forms.DateTimePicker();
            this.dgvNote = new System.Windows.Forms.DataGridView();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnMediaStudent = new System.Windows.Forms.Button();
            this.btnFiltrare = new System.Windows.Forms.Button();
            this.btnExportCSV = new System.Windows.Forms.Button();
            this.btnSituatieDisciplina = new System.Windows.Forms.Button();
            this.LStudent = new System.Windows.Forms.Label();
            this.LDisciplina = new System.Windows.Forms.Label();
            this.Ldata = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNote)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbStudenti
            // 
            this.cmbStudenti.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStudenti.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStudenti.FormattingEnabled = true;
            this.cmbStudenti.Location = new System.Drawing.Point(12, 45);
            this.cmbStudenti.Name = "cmbStudenti";
            this.cmbStudenti.Size = new System.Drawing.Size(360, 33);
            this.cmbStudenti.TabIndex = 0;
            this.cmbStudenti.SelectedIndexChanged += new System.EventHandler(this.cmbStudenti_SelectedIndexChanged);
            // 
            // cmbDiscipline
            // 
            this.cmbDiscipline.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiscipline.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDiscipline.FormattingEnabled = true;
            this.cmbDiscipline.Location = new System.Drawing.Point(12, 123);
            this.cmbDiscipline.Name = "cmbDiscipline";
            this.cmbDiscipline.Size = new System.Drawing.Size(360, 33);
            this.cmbDiscipline.TabIndex = 1;
            // 
            // txtNota
            // 
            this.txtNota.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNota.Location = new System.Drawing.Point(12, 162);
            this.txtNota.Name = "txtNota";
            this.txtNota.Size = new System.Drawing.Size(360, 30);
            this.txtNota.TabIndex = 2;
            // 
            // dtpData
            // 
            this.dtpData.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpData.Location = new System.Drawing.Point(12, 228);
            this.dtpData.Name = "dtpData";
            this.dtpData.Size = new System.Drawing.Size(360, 30);
            this.dtpData.TabIndex = 3;
            // 
            // dgvNote
            // 
            this.dgvNote.AllowDrop = true;
            this.dgvNote.AllowUserToAddRows = false;
            this.dgvNote.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvNote.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvNote.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvNote.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvNote.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvNote.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvNote.Location = new System.Drawing.Point(3, 293);
            this.dgvNote.Name = "dgvNote";
            this.dgvNote.ReadOnly = true;
            this.dgvNote.RowHeadersWidth = 51;
            this.dgvNote.RowTemplate.Height = 24;
            this.dgvNote.Size = new System.Drawing.Size(1017, 298);
            this.dgvNote.TabIndex = 4;
            this.dgvNote.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNote_CellContentClick);
            // 
            // btnModifica
            // 
            this.btnModifica.BackColor = System.Drawing.Color.Lime;
            this.btnModifica.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifica.Location = new System.Drawing.Point(892, 83);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(116, 109);
            this.btnModifica.TabIndex = 10;
            this.btnModifica.Text = "Modifica";
            this.btnModifica.UseVisualStyleBackColor = false;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.BackColor = System.Drawing.Color.Red;
            this.btnSterge.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSterge.Location = new System.Drawing.Point(770, 83);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(116, 109);
            this.btnSterge.TabIndex = 9;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = false;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // btnAdauga
            // 
            this.btnAdauga.BackColor = System.Drawing.Color.Lime;
            this.btnAdauga.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdauga.Location = new System.Drawing.Point(648, 83);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(116, 109);
            this.btnAdauga.TabIndex = 8;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = false;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // btnMediaStudent
            // 
            this.btnMediaStudent.BackColor = System.Drawing.Color.Cyan;
            this.btnMediaStudent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMediaStudent.Location = new System.Drawing.Point(387, 12);
            this.btnMediaStudent.Name = "btnMediaStudent";
            this.btnMediaStudent.Size = new System.Drawing.Size(124, 108);
            this.btnMediaStudent.TabIndex = 11;
            this.btnMediaStudent.Text = "Medie student";
            this.btnMediaStudent.UseVisualStyleBackColor = false;
            this.btnMediaStudent.Click += new System.EventHandler(this.btnMediaStudent_Click);
            // 
            // btnFiltrare
            // 
            this.btnFiltrare.BackColor = System.Drawing.Color.Cyan;
            this.btnFiltrare.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFiltrare.Location = new System.Drawing.Point(517, 141);
            this.btnFiltrare.Name = "btnFiltrare";
            this.btnFiltrare.Size = new System.Drawing.Size(124, 108);
            this.btnFiltrare.TabIndex = 12;
            this.btnFiltrare.Text = "Filtrare note";
            this.btnFiltrare.UseVisualStyleBackColor = false;
            this.btnFiltrare.Click += new System.EventHandler(this.btnFiltrare_Click);
            // 
            // btnExportCSV
            // 
            this.btnExportCSV.BackColor = System.Drawing.Color.Cyan;
            this.btnExportCSV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportCSV.Location = new System.Drawing.Point(517, 12);
            this.btnExportCSV.Name = "btnExportCSV";
            this.btnExportCSV.Size = new System.Drawing.Size(124, 108);
            this.btnExportCSV.TabIndex = 13;
            this.btnExportCSV.Text = "Export CSV";
            this.btnExportCSV.UseVisualStyleBackColor = false;
            this.btnExportCSV.Click += new System.EventHandler(this.btnExportCSV_Click);
            // 
            // btnSituatieDisciplina
            // 
            this.btnSituatieDisciplina.BackColor = System.Drawing.Color.Cyan;
            this.btnSituatieDisciplina.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSituatieDisciplina.Location = new System.Drawing.Point(387, 141);
            this.btnSituatieDisciplina.Name = "btnSituatieDisciplina";
            this.btnSituatieDisciplina.Size = new System.Drawing.Size(124, 108);
            this.btnSituatieDisciplina.TabIndex = 14;
            this.btnSituatieDisciplina.Text = "Situație promovare disciplină";
            this.btnSituatieDisciplina.UseVisualStyleBackColor = false;
            this.btnSituatieDisciplina.Click += new System.EventHandler(this.btnSituatieDisciplina_Click);
            // 
            // LStudent
            // 
            this.LStudent.BackColor = System.Drawing.Color.Transparent;
            this.LStudent.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LStudent.ForeColor = System.Drawing.Color.White;
            this.LStudent.Location = new System.Drawing.Point(12, 12);
            this.LStudent.Name = "LStudent";
            this.LStudent.Size = new System.Drawing.Size(360, 30);
            this.LStudent.TabIndex = 16;
            this.LStudent.Text = "Selectează student:";
            // 
            // LDisciplina
            // 
            this.LDisciplina.BackColor = System.Drawing.Color.Transparent;
            this.LDisciplina.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LDisciplina.ForeColor = System.Drawing.Color.White;
            this.LDisciplina.Location = new System.Drawing.Point(12, 90);
            this.LDisciplina.Name = "LDisciplina";
            this.LDisciplina.Size = new System.Drawing.Size(360, 30);
            this.LDisciplina.TabIndex = 17;
            this.LDisciplina.Text = "Selectează disciplina:";
            // 
            // Ldata
            // 
            this.Ldata.BackColor = System.Drawing.Color.Transparent;
            this.Ldata.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Ldata.ForeColor = System.Drawing.Color.White;
            this.Ldata.Location = new System.Drawing.Point(12, 195);
            this.Ldata.Name = "Ldata";
            this.Ldata.Size = new System.Drawing.Size(360, 30);
            this.Ldata.TabIndex = 18;
            this.Ldata.Text = "Selectează data:";
            // 
            // FormNote
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::CatalogC_.Properties.Resources.poza;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1032, 603);
            this.Controls.Add(this.Ldata);
            this.Controls.Add(this.LDisciplina);
            this.Controls.Add(this.LStudent);
            this.Controls.Add(this.btnSituatieDisciplina);
            this.Controls.Add(this.btnExportCSV);
            this.Controls.Add(this.btnFiltrare);
            this.Controls.Add(this.btnMediaStudent);
            this.Controls.Add(this.btnModifica);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.dgvNote);
            this.Controls.Add(this.dtpData);
            this.Controls.Add(this.txtNota);
            this.Controls.Add(this.cmbDiscipline);
            this.Controls.Add(this.cmbStudenti);
            this.Name = "FormNote";
            this.Text = "FormNote";
            this.Load += new System.EventHandler(this.FormNote_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNote)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbStudenti;
        private System.Windows.Forms.ComboBox cmbDiscipline;
        private System.Windows.Forms.TextBox txtNota;
        private System.Windows.Forms.DateTimePicker dtpData;
        private System.Windows.Forms.DataGridView dgvNote;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnMediaStudent;
        private System.Windows.Forms.Button btnFiltrare;
        private System.Windows.Forms.Button btnExportCSV;
        private System.Windows.Forms.Button btnSituatieDisciplina;
        private System.Windows.Forms.Label LStudent;
        private System.Windows.Forms.Label LDisciplina;
        private System.Windows.Forms.Label Ldata;
    }
}