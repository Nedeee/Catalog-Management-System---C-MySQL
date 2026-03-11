using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CatalogC_.Models;
using MySql.Data.MySqlClient;

namespace CatalogC_.DataAccessLayer
{
    public static class StudentDAL
    {
        private static string connStr = "Server=localhost;Database=catalog;Uid=user_catalog1;Pwd=SperSaMearga;";

        public static List<Student> GetAllStudents()
        {
            var studenti = new List<Student>();

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM studenti";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    studenti.Add(new Student
                    {
                        Id = reader.GetInt32("id"),
                        Nume = reader.GetString("nume"),
                        Prenume = reader.GetString("prenume"),
                        Email = reader.GetString("email"),
                        Grupa = reader.GetString("grupa")
                    });
                }
            }

            return studenti;
        }

        public static void AddStudent(Student s)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "INSERT INTO studenti (nume, prenume, email, grupa) VALUES (@nume, @prenume, @email, @grupa)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nume", s.Nume);
                cmd.Parameters.AddWithValue("@prenume", s.Prenume);
                cmd.Parameters.AddWithValue("@email", s.Email);
                cmd.Parameters.AddWithValue("@grupa", s.Grupa);
                cmd.ExecuteNonQuery();
            }
        }

        public static void UpdateStudent(Student s)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "UPDATE studenti SET nume=@nume, prenume=@prenume, email=@email, grupa=@grupa WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", s.Id);
                cmd.Parameters.AddWithValue("@nume", s.Nume);
                cmd.Parameters.AddWithValue("@prenume", s.Prenume);
                cmd.Parameters.AddWithValue("@email", s.Email);
                cmd.Parameters.AddWithValue("@grupa", s.Grupa);
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteStudent(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "DELETE FROM studenti WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}

