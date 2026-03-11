using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CatalogC_.Models;
using MySql.Data.MySqlClient;

namespace CatalogC_.DataAccessLayer
{
    class DisciplinaDAL
    {
        private static string connStr = "Server=localhost;Database=catalog;Uid=user_catalog1;Pwd=SperSaMearga;";

        public static List<Disciplina> GetAll()
        {
            var list = new List<Disciplina>();

            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM discipline", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Disciplina
                    {
                        Id = reader.GetInt32("id"),
                        Nume = reader.GetString("nume"),
                        Acronim = reader.GetString("acronim"),
                        TipEvaluare = reader.GetString("tip_evaluare")
                    });
                }
            }

            return list;
        }

        public static void Add(Disciplina d)
        {
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                var cmd = new MySqlCommand("INSERT INTO discipline (nume, acronim, tip_evaluare) VALUES (@n, @a, @t)", conn);
                cmd.Parameters.AddWithValue("@n", d.Nume);
                cmd.Parameters.AddWithValue("@a", d.Acronim);
                cmd.Parameters.AddWithValue("@t", d.TipEvaluare);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Update(Disciplina d)
        {
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                var cmd = new MySqlCommand("UPDATE discipline SET nume=@n, acronim=@a, tip_evaluare=@t WHERE id=@id", conn);
                cmd.Parameters.AddWithValue("@id", d.Id);
                cmd.Parameters.AddWithValue("@n", d.Nume);
                cmd.Parameters.AddWithValue("@a", d.Acronim);
                cmd.Parameters.AddWithValue("@t", d.TipEvaluare);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Delete(int id)
        {
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                var cmd = new MySqlCommand("DELETE FROM discipline WHERE id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}

