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
    public partial class FormNote: Form
    {
        private List<Student> studenti;
        private List<Disciplina> discipline;

        public FormNote()
        {
            InitializeComponent();
            ConfigurareGrid();
            IncarcaComboBoxuri();
            AfiseazaNote();
            this.FormBorderStyle = FormBorderStyle.None;
            this.ControlBox = false;
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.ShowIcon = false;
            this.ShowInTaskbar = false; 
        }

        private void ConfigurareGrid()
        {
            dgvNote.ReadOnly = true;
            dgvNote.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNote.AllowUserToAddRows = false;
            dgvNote.AllowUserToDeleteRows = false;
        }

        private void IncarcaComboBoxuri()
        {
            studenti = StudentDAL.GetAllStudents();
            discipline = DisciplinaDAL.GetAll();

          
            var studentiAfisati = new List<Student>
    {
        new Student { Id = -1, Nume = "(toți)", Prenume = " " }
    };
            studentiAfisati.AddRange(studenti);

            cmbStudenti.DataSource = null;
            cmbStudenti.DataSource = studentiAfisati;
            cmbStudenti.DisplayMember = "NumeComplet"; 
            cmbStudenti.ValueMember = "Id";
            cmbStudenti.SelectedIndex = 0;

            var disciplineAfisate = new List<Disciplina>
    {
        new Disciplina { Id = -1, Nume = "(toate disciplinele)" }
    };
            disciplineAfisate.AddRange(discipline);

            cmbDiscipline.DataSource = null;
            cmbDiscipline.DataSource = disciplineAfisate;
            cmbDiscipline.DisplayMember = "Nume";
            cmbDiscipline.ValueMember = "Id";
            cmbDiscipline.SelectedIndex = 0;
        }


        private void AfiseazaNote()
        {
            dgvNote.DataSource = null;
            dgvNote.DataSource = NotaDAL.GetAll();
            int rowHeight = dgvNote.RowTemplate.Height;
            int headerHeight = dgvNote.ColumnHeadersHeight;

            dgvNote.Height = (dgvNote.Rows.Count * rowHeight) + headerHeight + 2;

        
            dgvNote.Columns["Id"].FillWeight = 20;
            dgvNote.Columns["StudentId"].FillWeight = 50;
            dgvNote.Columns["DisciplinaId"].FillWeight = 50;
            dgvNote.Columns["StudentNumeComplet"].FillWeight = 120;
            dgvNote.Columns["DisciplinaNume"].FillWeight = 120;
            dgvNote.Columns["ValoareNota"].FillWeight = 60;
            dgvNote.Columns["DataNotarii"].FillWeight = 70;
            if (dgvNote.Columns["DataNotarii"] != null)
            {
                dgvNote.Columns["DataNotarii"].DefaultCellStyle.Format = "dd.MM.yyyy"; // sau "yyyy-MM-dd"
          
            }
        }

        private void ClearInputs()
        {
            cmbStudenti.SelectedIndex = -1;
            cmbDiscipline.SelectedIndex = -1;
            txtNota.Text = "Notă între 1 și 10";
            txtNota.ForeColor = Color.Gray;
            dtpData.Value = DateTime.Today;
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            if (cmbStudenti.SelectedIndex == -1 || cmbDiscipline.SelectedIndex == -1)
            {
                MessageBox.Show("Selectează un student și o disciplină.");
                return;
            }
            if ((int)cmbStudenti.SelectedValue == -1 || (int)cmbDiscipline.SelectedValue == -1)
            {
                MessageBox.Show("Nu poți adăuga sau modifica fără să selectezi un student și o disciplină.");
                return;
            }


            if (txtNota.ForeColor == Color.Gray)
            {
                MessageBox.Show("Introduceți o notă validă.");
                return;
            }

            if (!int.TryParse(txtNota.Text.Trim(), out int nota) || nota < 1 || nota > 10)
            {
                MessageBox.Show("Nota trebuie să fie un număr între 1 și 10.");
                return;
            }

            try
            {
                var n = new Nota
                {
                    StudentId = (int)cmbStudenti.SelectedValue,
                    DisciplinaId = (int)cmbDiscipline.SelectedValue,
                    ValoareNota = nota,
                    DataNotarii = dtpData.Value
                };

                NotaDAL.Add(n);
                AfiseazaNote();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la adăugare: " + ex.Message);
            }
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (dgvNote.SelectedRows.Count == 0)
        {
            MessageBox.Show("Selectează o notă pentru modificare.");
            return;
         }
            if ((int)cmbStudenti.SelectedValue == -1 || (int)cmbDiscipline.SelectedValue == -1)
            {
                MessageBox.Show("Nu poți adăuga sau modifica fără să selectezi un student și o disciplină.");
                return;
            }

            if (cmbStudenti.SelectedIndex == -1 ||
                cmbDiscipline.SelectedIndex == -1 ||
                txtNota.ForeColor == Color.Gray)
        {
            MessageBox.Show("Completează toate câmpurile înainte de a modifica.");
            return;
        }

            if (!int.TryParse(txtNota.Text, out int nota) || nota < 1 || nota > 10)
        {
            MessageBox.Show("Nota trebuie să fie un număr între 1 și 10.");
            return;
        }

        try
        {
            var row = dgvNote.SelectedRows[0];

            var n = new Nota
        {
            Id = Convert.ToInt32(row.Cells["Id"].Value),
            StudentId = (int)cmbStudenti.SelectedValue,
            DisciplinaId = (int)cmbDiscipline.SelectedValue,
            ValoareNota = nota,
            DataNotarii = dtpData.Value
        };

        NotaDAL.Update(n);
        AfiseazaNote();
        ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Eroare la modificare: " + ex.Message);
        }
        }


        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (dgvNote.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvNote.SelectedRows[0].Cells["Id"].Value);
                NotaDAL.Delete(id);
                AfiseazaNote();
                ClearInputs();
            }
        }
        private void dgvNote_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvNote.SelectedRows.Count > 0)
            {
                var row = dgvNote.SelectedRows[0];

                txtNota.Text = row.Cells["ValoareNota"].Value.ToString();
                dtpData.Value = Convert.ToDateTime(row.Cells["DataNotarii"].Value);

                string studentNume = row.Cells["StudentNumeComplet"].Value.ToString();
                string disciplinaNume = row.Cells["DisciplinaNume"].Value.ToString();

                cmbStudenti.SelectedIndex = cmbStudenti.FindStringExact(studenti.FirstOrDefault(s =>
                    $"{s.Nume} {s.Prenume}" == studentNume)?.Prenume);

                cmbDiscipline.SelectedIndex = cmbDiscipline.FindStringExact(disciplinaNume);
            }
        }

        private void btnMediaStudent_Click(object sender, EventArgs e)
        {
            if (cmbStudenti.SelectedItem == null)
            {
                MessageBox.Show("Selectează un student.");
                return;
            }

            var student = (Student)cmbStudenti.SelectedItem;

            var noteStudent = NotaDAL.GetAll()
                .Where(n => n.StudentId == student.Id)
                .Select(n => n.ValoareNota)
                .ToList();

            if (noteStudent.Count == 0)
            {
                MessageBox.Show("Studentul nu are note înregistrate.");
                return;
            }

            double media = noteStudent.Average();
            MessageBox.Show($"Media generală: {media:F2}");
        }


        private void btnFiltrare_Click(object sender, EventArgs e)
        {
            int studentId = (int)cmbStudenti.SelectedValue;
            int disciplinaId = (int)cmbDiscipline.SelectedValue;

            var filtrate = NotaDAL.GetAll()
                .Where(n =>
                    (studentId == -1 || n.StudentId == studentId) &&
                    (disciplinaId == -1 || n.DisciplinaId == disciplinaId))
                .ToList();

            dgvNote.DataSource = null;
            dgvNote.DataSource = filtrate;
        }


        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = "catalog_export.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var note = NotaDAL.GetAll();
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("Student,Disciplina,Nota,Data");

                foreach (var n in note)
                {
                    sb.AppendLine($"{n.StudentNumeComplet},{n.DisciplinaNume},{n.ValoareNota},{n.DataNotarii:yyyy-MM-dd}");
                }

                System.IO.File.WriteAllText(sfd.FileName, sb.ToString());
                MessageBox.Show("Export realizat cu succes!");
            }
        }

        private void btnSituatieDisciplina_Click(object sender, EventArgs e)
        {
            var disciplina = (Disciplina)cmbDiscipline.SelectedItem;

            var note = NotaDAL.GetAll()
                .Where(n => n.DisciplinaId == disciplina.Id)
                .ToList();

            if (note.Count == 0)
            {
                MessageBox.Show("Nu există note pentru această disciplină.");
                return;
            }

            int promovati = note.Count(n => n.ValoareNota >= 5);
            int total = note.Count;

            MessageBox.Show($"Disciplina: {disciplina.Nume}\n" +
                            $"✅ Promovați: {promovati}\n" +
                            $"❌ Nepromovați: {total - promovati}");
        }

        private void dgvNote_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FormNote_Load(object sender, EventArgs e)
        {
            SetPlaceholder(txtNota, "Notă între 1 și 10");


            IncarcaComboBoxuri(); // face tot
            AfiseazaNote();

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

        private void cmbStudenti_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
