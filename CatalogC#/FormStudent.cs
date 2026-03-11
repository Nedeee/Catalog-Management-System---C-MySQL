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
    public partial class FormStudent: Form
    {
        public FormStudent()
        {
            InitializeComponent();
            dgvStudenti.ReadOnly = true;
            dgvStudenti.AllowUserToAddRows = false;
            dgvStudenti.AllowUserToDeleteRows = false;
            AfiseazaStudenti();
            this.FormBorderStyle = FormBorderStyle.None;
            this.ControlBox = false;
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
        }

        private void AfiseazaStudenti()
        {
            dgvStudenti.DataSource = null;
            dgvStudenti.DataSource = StudentDAL.GetAllStudents();
            if (dgvStudenti.Columns["NumeComplet"] != null)
                dgvStudenti.Columns["NumeComplet"].Visible = false;
            int rowHeight = dgvStudenti.RowTemplate.Height;
            int headerHeight = dgvStudenti.ColumnHeadersHeight;

            dgvStudenti.Height = (dgvStudenti.Rows.Count * rowHeight) + headerHeight + 2;
            dgvStudenti.Columns["Id"].FillWeight = 20; 


            dgvStudenti.Columns["Nume"].FillWeight = 100;
            dgvStudenti.Columns["Prenume"].FillWeight = 100;
            dgvStudenti.Columns["Email"].FillWeight = 120;

        }
        private bool CampuriComplete()
        {
            return txtNume.ForeColor != Color.Gray &&
                   txtPrenume.ForeColor != Color.Gray &&
                   txtEmail.ForeColor != Color.Gray &&
                   txtGrupa.ForeColor != Color.Gray;
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (!CampuriComplete())
            {
                MessageBox.Show("Completează toate câmpurile înainte de a adăuga.");
                return;
            }

            try
            {
                var s = new Student
                {
                    Nume = txtNume.Text.Trim(),
                    Prenume = txtPrenume.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Grupa = txtGrupa.Text.Trim()
                };

                StudentDAL.AddStudent(s);
                AfiseazaStudenti();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la adăugare: " + ex.Message);
            }
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (dgvStudenti.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectează un student pentru modificare.");
                return;
            }

            if (!CampuriComplete())
            {
                MessageBox.Show("Completează toate câmpurile înainte de a modifica.");
                return;
            }

            try
            {
                var row = dgvStudenti.SelectedRows[0];

                var s = new Student
                {
                    Id = Convert.ToInt32(row.Cells["Id"].Value),
                    Nume = txtNume.Text.Trim(),
                    Prenume = txtPrenume.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Grupa = txtGrupa.Text.Trim()
                };

                StudentDAL.UpdateStudent(s);
                AfiseazaStudenti();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la modificare: " + ex.Message);
            }
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (dgvStudenti.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectează un student pentru ștergere.");
                return;
            }

            try
            {
                int id = Convert.ToInt32(dgvStudenti.SelectedRows[0].Cells["Id"].Value);
                StudentDAL.DeleteStudent(id);
                AfiseazaStudenti();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la ștergere: " + ex.Message);
            }
        }

        private void dgvStudenti_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudenti.SelectedRows.Count > 0)
            {
                var row = dgvStudenti.SelectedRows[0];
                txtNume.Text = row.Cells["Nume"].Value.ToString();
                txtPrenume.Text = row.Cells["Prenume"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtGrupa.Text = row.Cells["Grupa"].Value.ToString();

                txtNume.ForeColor = txtPrenume.ForeColor =
                txtEmail.ForeColor = txtGrupa.ForeColor = Color.Black;
            }
        }
        private void ClearInputs()
        {
            txtNume.Clear();
            txtPrenume.Clear();
            txtEmail.Clear();
            txtGrupa.Clear();
        }

        private void FormStudent_Load(object sender, EventArgs e)
        {
            SetPlaceholder(txtNume, "Nume student");
            SetPlaceholder(txtPrenume, "Prenume student");
            SetPlaceholder(txtEmail, "Email instituțional");
            SetPlaceholder(txtGrupa, "Grupa");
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

        private void dgvStudenti_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
