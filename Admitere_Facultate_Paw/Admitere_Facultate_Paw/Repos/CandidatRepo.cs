using Admitere_Facultate_Paw.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admitere_Facultate_Paw.Repos
{
    public class CandidatRepo
    {

        private const string CONNECTION_STRING =
            @"Data Source=(LocalDB)\MSSQLLocalDB;" +
            @"AttachDbFilename=|DataDirectory|\AdmitereFacultateDB.mdf;" +
            @"Integrated Security=True";

        
        public void Add(Candidat c)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                string sql = "INSERT INTO Candidati (Nume, Prenume, Email) VALUES (@n, @p, @e)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@n", c.Nume);
                    cmd.Parameters.AddWithValue("@p", c.Prenume);
                    cmd.Parameters.AddWithValue("@e", c.Email);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Candidat c)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                string sql = "UPDATE Candidati SET Nume=@n, Prenume=@p, Email=@e WHERE Id=@id";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@n", c.Nume);
                    cmd.Parameters.AddWithValue("@p", c.Prenume);
                    cmd.Parameters.AddWithValue("@e", c.Email);
                    cmd.Parameters.AddWithValue("@id", c.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

      


        public List<Candidat> GetAll()
        {
            List<Candidat> lista = new List<Candidat>();

            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                
                string sql = "SELECT Id, Nume, Prenume, Email FROM Candidati";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                           
                            Candidat c = new Candidat(
                                reader.GetInt32(0),     
                                reader.GetString(1),     
                                reader.GetString(2),     
                                reader.GetString(3)      
                            );
                            lista.Add(c);
                        }
                    }
                }
            }
            return lista;
        }

        public void Delete(int idCandidat)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();

              
                string sqlStergeDosare = "DELETE FROM Dosare WHERE IdCandidat = @id";
                using (SqlCommand cmd1 = new SqlCommand(sqlStergeDosare, conn))
                {
                    cmd1.Parameters.AddWithValue("@id", idCandidat);
                    cmd1.ExecuteNonQuery();
                }

              
                string sqlStergeCandidat = "DELETE FROM Candidati WHERE Id = @id";
                using (SqlCommand cmd2 = new SqlCommand(sqlStergeCandidat, conn))
                {
                    cmd2.Parameters.AddWithValue("@id", idCandidat);
                    cmd2.ExecuteNonQuery();
                }
            }
        }
    }
}
