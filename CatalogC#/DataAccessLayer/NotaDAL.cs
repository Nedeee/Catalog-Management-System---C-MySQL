using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CatalogC_.Models;
using MySql.Data.MySqlClient;

namespace CatalogC_.DataAccessLayer
{
    public static class NotaDAL
    {
        private static string connStr = "Server=localhost;Database=catalog;Uid=user_catalog;Pwd=parola_ta;";

        public static List<Nota> GetAll()
        {
            var list = new List<Nota>();

            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = @"
                SELECT n.id, n.student_id, n.disciplina_id, n.nota, n.data_notarii,
                       CONCAT(s.nume, ' ', s.prenume) AS student_nume_complet,
                       d.nume AS disciplina_nume
                FROM note n
                JOIN studenti s ON s.id = n.student_id
                JOIN discipline d ON d.id = n.disciplina_id";

                var cmd = new MySqlCommand(query, conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Nota
                    {
                        Id = reader.GetInt32("id"),
                        StudentId = reader.GetInt32("student_id"),
                        DisciplinaId = reader.GetInt32("disciplina_id"),
                        ValoareNota = reader.GetInt32("nota"),
                        DataNotarii = reader.GetDateTime("data_notarii"),
                        StudentNumeComplet = reader.GetString("student_nume_complet"),
                        DisciplinaNume = reader.GetString("disciplina_nume")
                    });
                }
            }

            return list;
        }

        public static void Add(Nota nota)
        {
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                var cmd = new MySqlCommand(
                    "INSERT INTO note (student_id, disciplina_id, nota, data_notarii) VALUES (@sid, @did, @n, @d)", conn);
                cmd.Parameters.AddWithValue("@sid", nota.StudentId);
                cmd.Parameters.AddWithValue("@did", nota.DisciplinaId);
                cmd.Parameters.AddWithValue("@n", nota.ValoareNota);
                cmd.Parameters.AddWithValue("@d", nota.DataNotarii);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Delete(int id)
        {
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                var cmd = new MySqlCommand("DELETE FROM note WHERE id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Update(Nota nota)
        {
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                var cmd = new MySqlCommand(
                    "UPDATE note SET student_id=@sid, disciplina_id=@did, nota=@n, data_notarii=@d WHERE id=@id", conn);
                cmd.Parameters.AddWithValue("@id", nota.Id);
                cmd.Parameters.AddWithValue("@sid", nota.StudentId);
                cmd.Parameters.AddWithValue("@did", nota.DisciplinaId);
                cmd.Parameters.AddWithValue("@n", nota.ValoareNota);
                cmd.Parameters.AddWithValue("@d", nota.DataNotarii);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
