using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admitere_Facultate_Paw.Models
{
    public class AfisareIntegrala
    {

        public string Nume { get; set; }
        public string Prenume { get; set; }
        public double Medie { get; set; }
        public string Specializare { get; set; }
        public string Status { get; set; }
        public int IdSpecializare { get; set; }


        public AfisareIntegrala(string nume, string prenume, double medie, string specializare, string status, int idSpecializare)
        {
            Nume = nume;
            Prenume = prenume;
            Medie = medie;
            Specializare = specializare;
            Status = status;
            IdSpecializare = idSpecializare;
        }
    }
}
