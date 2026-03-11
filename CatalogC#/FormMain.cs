using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CatalogC_
{
    public partial class FormMain: Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void IncarcaFormInPanel(Form form)
        {
            panelContainer.Controls.Clear();
            form.TopLevel = false;
            form.Dock = DockStyle.Fill;
            panelContainer.Controls.Add(form);
            form.Show();
        }

        private void btnStudenti_Click(object sender, EventArgs e)
        {
            IncarcaFormInPanel(new FormStudent());
        }

        private void btnDiscipline_Click(object sender, EventArgs e)
        {
            IncarcaFormInPanel(new FormDisciplina());
        }

        private void btnNote_Click(object sender, EventArgs e)
        {
            IncarcaFormInPanel(new FormNote());
        }
        private void FormMain_Load(object sender, EventArgs e)
        {
            AfiseazaMesajInitial();
        }

        private void AfiseazaMesajInitial()
        {
            panelContainer.Controls.Clear();

            Label lblMesajInitial = new Label();
            lblMesajInitial.Name = "lblMesajInitial";
            lblMesajInitial.Text = "📚 Bine ai venit!\nSelectează o secțiune din meniu.";
            lblMesajInitial.Dock = DockStyle.Fill;
            lblMesajInitial.TextAlign = ContentAlignment.MiddleCenter;
            lblMesajInitial.Font = new Font("Segoe UI", 14, FontStyle.Bold);

            panelContainer.Controls.Add(lblMesajInitial);
        }
    }
}

