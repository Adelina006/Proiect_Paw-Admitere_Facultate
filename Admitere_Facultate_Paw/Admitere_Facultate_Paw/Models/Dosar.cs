using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admitere_Facultate_Paw.Models
{
    public class Dosar
    {
      

        public int Id { get; set; }
        public int IdCandidat { get; set; }
        public int IdSpecializare { get; set; }
        public DateTime DataInscrierii { get; set; }
        public StatusDosar Status { get; set; }

        public double MedieConcurs { get; set; }



        public Dosar(int id, int idCandidat, int idSpecializare, double medie, DateTime data, StatusDosar status)
        {
            Id = id;
            IdCandidat = idCandidat;
            IdSpecializare = idSpecializare;
            MedieConcurs = medie;
            DataInscrierii = data;
            Status = status;
        }

        public Dosar() { }
    }
}

