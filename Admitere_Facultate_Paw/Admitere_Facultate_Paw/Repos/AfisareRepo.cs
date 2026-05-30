using Admitere_Facultate_Paw.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admitere_Facultate_Paw.Repos
{
    public class AfisareRepo
    {
        private readonly string CONNECTION_STRING = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\AdmitereFacultateDB.mdf;Integrated Security=True";

        public List<AfisareIntegrala> GetAfisareIntegrala()
        {
            List<AfisareIntegrala> lista = new List<AfisareIntegrala>();

            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                string sql = @"SELECT c.Nume, c.Prenume, d.MedieConcurs, s.Denumire, d.StatusDosar, d.IdSpecializare 
               FROM Dosare d
               INNER JOIN Candidati c ON d.IdCandidat = c.Id
               INNER JOIN Specializari s ON d.IdSpecializare = s.Id";

                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
               
                    while (reader.Read())
                    {
                        
                        int statusValue = Convert.ToInt32(reader["StatusDosar"]);

                     
                        StatusDosar statusEnum = (StatusDosar)statusValue;

                        
                        lista.Add(new AfisareIntegrala(
                            reader["Nume"].ToString(),
                            reader["Prenume"].ToString(),
                            Convert.ToDouble(reader["MedieConcurs"]),
                            reader["Denumire"].ToString(),
                            statusEnum.ToString(), 
                            Convert.ToInt32(reader["IdSpecializare"])
                        ));
                    }
                    
                }
            }
            return lista;
        }
    }
}
