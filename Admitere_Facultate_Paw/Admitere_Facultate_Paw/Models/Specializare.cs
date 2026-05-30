using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admitere_Facultate_Paw.Models
{
    public class Specializare
    {
        public int Id { get; set; }
        public string Denumire { get; set; }
        public int LocuriBuget { get; set; }
        public int LocuriTaxa { get; set; }
        public Specializare(int id, string denumire, int locuriBuget, int locuriTaxa)
        {
            Id = id;
            Denumire = denumire;
            LocuriBuget = locuriBuget;
            LocuriTaxa = locuriTaxa;
        }

        public override string ToString()
        {
            return Denumire;
        }

        public Specializare() { }
    }
}
