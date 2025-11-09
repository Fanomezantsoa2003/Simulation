using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_N_3
{
    internal class Personne
    {
        public string Nom { get; set; }
        public int energy { get; set; }

        public Personne(string nom, int energy)
        {
            Nom = nom;
            this.energy = 50;
        }

        public void manger(Personne personne, int energySupplementaire)
        {
            personne.energy = personne.energy + energySupplementaire;
        }

        public void courrir(Personne personne, int distance)
        {
            personne.energy -= 12 * distance;
        }

        public void marcher(Personne personne, int distance)
        {
            personne.energy -= 4 * distance;
        }
    }
}
