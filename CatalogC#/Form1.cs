using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace CatalogC_
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnTestConexiune_Click(object sender, EventArgs e)
        {
            string connStr = "Server=localhost;Database=catalog;Uid=user_catalog1;Pwd=SperSaMearga;";
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    MessageBox.Show("✅ Conexiune reușită!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Eroare: " + ex.Message);
            }
        }
    }
}
