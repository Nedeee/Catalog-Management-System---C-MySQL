using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CatalogC_.DataAccessLayer;
using CatalogC_.Models;

namespace CatalogC_
{
    public partial class FormDisciplina: Form
    {
        public FormDisciplina()
        {
            InitializeComponent();
            ConfigurareGrid();
            PopuleazaComboBox();
            AfiseazaDiscipline();
            this.FormBorderStyle = FormBorderStyle.None;
            this.ControlBox = false;
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.ShowIcon = false;
            this.ShowInTaskbar = false; 

        }
        private void ConfigurareGrid()
        {
            dgvDisciplina.ReadOnly = true;
            dgvDisciplina.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDisciplina.AllowUserToAddRows = false;
            dgvDisciplina.AllowUserToDeleteRows = false;
        }
        private void PopuleazaComboBox()
        {
            cmbTipEvaluare.Items.Clear();
            cmbTipEvaluare.Items.Add("Examen");
            cmbTipEvaluare.Items.Add("Colocviu");
            cmbTipEvaluare.SelectedIndex = 0;
        }
        private void AfiseazaDiscipline()
        {
            dgvDisciplina.DataSource = null;
            dgvDisciplina.DataSource = DisciplinaDAL.GetAll();
            int rowHeight = dgvDisciplina.RowTemplate.Height;
            int headerHeight = dgvDisciplina.ColumnHeadersHeight;

            dgvDisciplina.Height = (dgvDisciplina.Rows.Count * rowHeight) + headerHeight + 2;
            


        }
        private void ClearInputs()
        {
            txtNume.Text = "Nume disciplină";
            txtAcronim.Text = "Acronim";
            txtNume.ForeColor = txtAcronim.ForeColor = Color.Gray;
            cmbTipEvaluare.SelectedIndex = -1;
        }


        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (txtNume.ForeColor == Color.Gray || txtAcronim.ForeColor == Color.Gray || cmbTipEvaluare.SelectedIndex == 0)
            {
                MessageBox.Show("Completează toate câmpurile înainte de a adăuga.");
                return;
            }
            var d = new Disciplina
            {
                Nume = txtNume.Text,
                Acronim = txtAcronim.Text,
                TipEvaluare = cmbTipEvaluare.SelectedItem.ToString()
            };

            DisciplinaDAL.Add(d);
            AfiseazaDiscipline();
            ClearInputs();
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
           
            if (dgvDisciplina.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvDisciplina.SelectedRows[0].Cells["Id"].Value);
                DisciplinaDAL.Delete(id);
                AfiseazaDiscipline();
                ClearInputs();
            }
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (txtNume.ForeColor == Color.Gray || txtAcronim.ForeColor == Color.Gray || cmbTipEvaluare.SelectedIndex == 0)
            {
                MessageBox.Show("Completează toate câmpurile înainte de a modifica.");
                return;
            }
            if (dgvDisciplina.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectează o disciplină pentru modificare.");
                return;
            }

            try
            {
                var row = dgvDisciplina.SelectedRows[0];

                var d = new Disciplina
                {
                    Id = Convert.ToInt32(row.Cells["Id"].Value),
                    Nume = txtNume.ForeColor == Color.Gray
                        ? row.Cells["Nume"].Value.ToString()
                        : txtNume.Text.Trim(),
                    Acronim = txtAcronim.ForeColor == Color.Gray
                        ? row.Cells["Acronim"].Value.ToString()
                        : txtAcronim.Text.Trim(),
                    TipEvaluare = cmbTipEvaluare.SelectedIndex == -1
                        ? row.Cells["TipEvaluare"].Value.ToString()
                        : cmbTipEvaluare.SelectedItem.ToString()
                };

                DisciplinaDAL.Update(d);
                AfiseazaDiscipline();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la modificare: " + ex.Message);
            }
        }

        private void dgvDiscipline_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDisciplina.SelectedRows.Count > 0)
            {
                var row = dgvDisciplina.SelectedRows[0];
                txtNume.Text = row.Cells["Nume"].Value.ToString();
                txtAcronim.Text = row.Cells["Acronim"].Value.ToString();
                cmbTipEvaluare.SelectedItem = row.Cells["TipEvaluare"].Value.ToString();
            }
        }

        private void dgvDisciplina_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            

        }

        private void FormDisciplina_Load(object sender, EventArgs e)
        {
            SetPlaceholder(txtNume, "Nume disciplină");
            SetPlaceholder(txtAcronim, "Acronim");

            cmbTipEvaluare.SelectedIndex = -1; 

            AfiseazaDiscipline();
        }
        private void SetPlaceholder(TextBox txt, string placeholder)
        {
            txt.Text = placeholder;
            txt.ForeColor = Color.Gray;

            txt.Enter += (s, e) =>
            {
                if (txt.Text == placeholder)
                {
                    txt.Text = "";
                    txt.ForeColor = Color.Black;
                }
            };

            txt.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    txt.Text = placeholder;
                    txt.ForeColor = Color.Gray;
                }
            };
        }

    }
}
