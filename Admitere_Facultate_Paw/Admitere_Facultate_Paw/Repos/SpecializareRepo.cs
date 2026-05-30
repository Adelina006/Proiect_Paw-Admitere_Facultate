using Admitere_Facultate_Paw.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admitere_Facultate_Paw.Repos
{
    public class SpecializareRepo
    {
        private const string CONNECTION_STRING =
            @"Data Source=(LocalDB)\MSSQLLocalDB;" +
            @"AttachDbFilename=|DataDirectory|\AdmitereFacultateDB.mdf;" +
            @"Integrated Security=True";


        public void Add(Specializare sp)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                string sql = "INSERT INTO Specializari (Denumire, LocuriBuget, LocuriTaxa) " +
                             "VALUES (@denumire, @buget, @taxa)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@denumire", sp.Denumire);
                    cmd.Parameters.AddWithValue("@buget", sp.LocuriBuget);
                    cmd.Parameters.AddWithValue("@taxa", sp.LocuriTaxa);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Specializare> GetAll()
        {
            List<Specializare> lista = new List<Specializare>();

            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                string sql = "SELECT Id, Denumire, LocuriBuget, LocuriTaxa FROM Specializari";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Specializare sp = new Specializare(
                                reader.GetInt32(0),      
                                reader.GetString(1),     
                                reader.GetInt32(2),      
                                reader.GetInt32(3)      
                            );
                            lista.Add(sp);
                        }
                    }
                }
            }
            return lista;
        }

        public void Update(Specializare s)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                string sql = "UPDATE Specializari SET Denumire=@den, LocuriBuget=@lb, LocuriTaxa=@lt WHERE Id=@id";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@den", s.Denumire);
                    cmd.Parameters.AddWithValue("@lb", s.LocuriBuget);
                    cmd.Parameters.AddWithValue("@lt", s.LocuriTaxa);
                    cmd.Parameters.AddWithValue("@id", s.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }


        

    }
}
