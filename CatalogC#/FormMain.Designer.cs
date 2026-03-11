namespace CatalogC_
{
    partial class FormMain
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
            this.btnStudenti = new System.Windows.Forms.Button();
            this.btnDiscipline = new System.Windows.Forms.Button();
            this.btnNote = new System.Windows.Forms.Button();
            this.panelMeniu = new System.Windows.Forms.Panel();
            this.panelContainer = new System.Windows.Forms.Panel();
            this.lblMesajInitial = new System.Windows.Forms.Label();
            this.panelMeniu.SuspendLayout();
            this.panelContainer.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnStudenti
            // 
            this.btnStudenti.BackColor = System.Drawing.Color.Cyan;
            this.btnStudenti.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStudenti.Location = new System.Drawing.Point(294, 0);
            this.btnStudenti.Name = "btnStudenti";
            this.btnStudenti.Size = new System.Drawing.Size(141, 54);
            this.btnStudenti.TabIndex = 0;
            this.btnStudenti.Text = "Studenți";
            this.btnStudenti.UseVisualStyleBackColor = false;
            this.btnStudenti.Click += new System.EventHandler(this.btnStudenti_Click);
            // 
            // btnDiscipline
            // 
            this.btnDiscipline.BackColor = System.Drawing.Color.Cyan;
            this.btnDiscipline.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDiscipline.Location = new System.Drawing.Point(0, 0);
            this.btnDiscipline.Name = "btnDiscipline";
            this.btnDiscipline.Size = new System.Drawing.Size(141, 54);
            this.btnDiscipline.TabIndex = 1;
            this.btnDiscipline.Text = "Discipline";
            this.btnDiscipline.UseVisualStyleBackColor = false;
            this.btnDiscipline.Click += new System.EventHandler(this.btnDiscipline_Click);
            // 
            // btnNote
            // 
            this.btnNote.BackColor = System.Drawing.Color.Cyan;
            this.btnNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNote.Location = new System.Drawing.Point(147, 0);
            this.btnNote.Name = "btnNote";
            this.btnNote.Size = new System.Drawing.Size(141, 54);
            this.btnNote.TabIndex = 2;
            this.btnNote.Text = "Note";
            this.btnNote.UseVisualStyleBackColor = false;
            this.btnNote.Click += new System.EventHandler(this.btnNote_Click);
            // 
            // panelMeniu
            // 
            this.panelMeniu.Controls.Add(this.btnStudenti);
            this.panelMeniu.Controls.Add(this.btnNote);
            this.panelMeniu.Controls.Add(this.btnDiscipline);
            this.panelMeniu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMeniu.Location = new System.Drawing.Point(0, 0);
            this.panelMeniu.Name = "panelMeniu";
            this.panelMeniu.Size = new System.Drawing.Size(1032, 54);
            this.panelMeniu.TabIndex = 3;
            // 
            // panelContainer
            // 
            this.panelContainer.BackgroundImage = global::CatalogC_.Properties.Resources.poza_de_fundal_pentru_telefon;
            this.panelContainer.Controls.Add(this.lblMesajInitial);
            this.panelContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContainer.Location = new System.Drawing.Point(0, 54);
            this.panelContainer.Name = "panelContainer";
            this.panelContainer.Size = new System.Drawing.Size(1032, 549);
            this.panelContainer.TabIndex = 4;
            // 
            // lblMesajInitial
            // 
            this.lblMesajInitial.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblMesajInitial.BackColor = System.Drawing.Color.Transparent;
            this.lblMesajInitial.Font = new System.Drawing.Font("Impact", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMesajInitial.ForeColor = System.Drawing.Color.White;
            this.lblMesajInitial.Location = new System.Drawing.Point(311, 147);
            this.lblMesajInitial.Name = "lblMesajInitial";
            this.lblMesajInitial.Size = new System.Drawing.Size(437, 235);
            this.lblMesajInitial.TabIndex = 0;
            this.lblMesajInitial.Text = "Catalog Universitar";
            this.lblMesajInitial.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1032, 603);
            this.Controls.Add(this.panelContainer);
            this.Controls.Add(this.panelMeniu);
            this.Name = "FormMain";
            this.Text = "FormMain";
            this.panelMeniu.ResumeLayout(false);
            this.panelContainer.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnStudenti;
        private System.Windows.Forms.Button btnDiscipline;
        private System.Windows.Forms.Button btnNote;
        private System.Windows.Forms.Panel panelMeniu;
        private System.Windows.Forms.Panel panelContainer;
        private System.Windows.Forms.Label lblMesajInitial;
    }
}