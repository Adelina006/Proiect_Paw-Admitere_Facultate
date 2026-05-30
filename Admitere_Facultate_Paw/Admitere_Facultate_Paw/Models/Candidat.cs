using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admitere_Facultate_Paw.Models
{
    public class Candidat
    {

      
        private string _nume;
        private string _prenume;

        public int Id { get; set; }

      
        public string Nume
        {
            get => _nume;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 2)
                    throw new ArgumentException("Numele trebuie să aibă cel puțin 2 caractere");
                _nume = value.Trim();
            }
        }

        public string Prenume
        {
            get => _prenume;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 2)
                    throw new ArgumentException("Prenumele trebuie să aibă cel puțin 2 caractere");
                _prenume = value.Trim();
            }
        }

        public string Email { get; set; }


        public Candidat(int id, string nume, string prenume, string email)
        {
            Id = id;
            Nume = nume;
            Prenume = prenume;
            Email = email;
        }

        public string NumeComplet => $"{Nume} {Prenume}";

        public override string ToString() => NumeComplet;

        public Candidat() { }
    }
}

