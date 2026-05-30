using Admitere_Facultate_Paw.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admitere_Facultate_Paw.Repos
{
    public class DosarRepo
    {

        private const string CONNECTION_STRING = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\AdmitereFacultateDB.mdf;Integrated Security=True";

        public List<Dosar> GetAll()
        {
            List<Dosar> lista = new List<Dosar>();
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                string sql = "SELECT Id, IdCandidat, IdSpecializare, MedieConcurs, DataInscrierii, StatusDosar FROM Dosare";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        lista.Add(new Dosar(
                            r.GetInt32(0), r.GetInt32(1), r.GetInt32(2),
                            r.GetDouble(3), r.GetDateTime(4), (StatusDosar)r.GetInt32(5)
                        ));
                    }
                }
            }
            return lista;
        }

        public void Add(Dosar d)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                string sql = "INSERT INTO Dosare (IdCandidat, IdSpecializare, MedieConcurs, DataInscrierii, StatusDosar) VALUES (@idC, @idS, @medie, @data, @status)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idC", d.IdCandidat);
                    cmd.Parameters.AddWithValue("@idS", d.IdSpecializare);
                    cmd.Parameters.AddWithValue("@medie", d.MedieConcurs);
                    cmd.Parameters.AddWithValue("@data", d.DataInscrierii);
                    cmd.Parameters.AddWithValue("@status", (int)d.Status);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Dosar d)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                string sql = "UPDATE Dosare SET IdCandidat=@idC, IdSpecializare=@idS, MedieConcurs=@medie, DataInscrierii=@data, StatusDosar=@status WHERE Id=@id";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idC", d.IdCandidat);
                    cmd.Parameters.AddWithValue("@idS", d.IdSpecializare);
                    cmd.Parameters.AddWithValue("@medie", d.MedieConcurs);
                    cmd.Parameters.AddWithValue("@data", d.DataInscrierii);
                    cmd.Parameters.AddWithValue("@status", (int)d.Status);
                    cmd.Parameters.AddWithValue("@id", d.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                string sql = "DELETE FROM Dosare WHERE Id = @id";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

