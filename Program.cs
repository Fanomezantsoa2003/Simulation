using System;

namespace TP_N_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Personne personne1 = new Personne("Alice", 50);
            Personne personne2 = new Personne("Bob", 50);
            Console.WriteLine($"{personne1.Nom} a {personne1.energy} d'énergie.");

            Console.WriteLine("---- Actions ----");

            Console.WriteLine("Manger(1) Courrir(2) Marcher(3): ");

            string action = Console.ReadLine();

            if (action == "1")
            {
                Console.WriteLine("Riz(1) Pain(2) Spaghetti(3): ");
                string choixNourriture = Console.ReadLine();

                if (choixNourriture == "1")
                {
                    Console.WriteLine("Quelle quantité de riz voulez-vous manger?");
                    string quantiteRiz = Console.ReadLine();

                    personne1.manger(personne1, int.Parse(quantiteRiz) / 25);
                    Console.WriteLine($"{personne1.Nom} a mangé {quantiteRiz}g de riz et a maintenant {personne1.energy} d'énergie.");
                }
                else if (choixNourriture == "2")
                {
                    Console.WriteLine("Quelle quantité de pain voulez-vous manger?");
                    string quantitePain = Console.ReadLine();
                    personne1.manger(personne1, int.Parse(quantitePain) / 20);
                    Console.WriteLine($"{personne1.Nom} a mangé {quantitePain}g de pain et a maintenant {personne1.energy} d'énergie.");
                }
                else if (choixNourriture == "3")
                {
                    Console.WriteLine("Quelle quantité de spaghetti voulez-vous manger?");
                    string quantiteSpaghetti = Console.ReadLine();
                    personne1.manger(personne1, int.Parse(quantiteSpaghetti) / 20);
                    Console.WriteLine($"{personne1.Nom} a mangé {quantiteSpaghetti}g de spaghetti et a maintenant {personne1.energy} d'énergie.");
                }
                else
                {
                    Console.WriteLine("Nourriture non reconnue.");
                }
            }
            else if (action == "2")
            {
                Console.WriteLine("Quelle distance voulez-vous courir?");
                string distanceCourir = Console.ReadLine();
                personne1.courrir(personne1, int.Parse(distanceCourir));
                Console.WriteLine($"{personne1.Nom} a couru {distanceCourir} km et a maintenant {personne1.energy} d'énergie.");
            }
            else if (action == "3")
            {
                Console.WriteLine("Quelle distance voulez-vous marcher?");
                string distanceMarcher = Console.ReadLine();
                personne1.marcher(personne1, int.Parse(distanceMarcher));
                Console.WriteLine($"{personne1.Nom} a marché {distanceMarcher} km et a maintenant {personne1.energy} d'énergie.");
            }
            else
            {
                Console.WriteLine("Action non reconnue.");
            }

            //int quantite = 100;
            //int energySupplementaireRiz = quantite/25;

            //personne1.courrir(personne1, 2);
            //Console.WriteLine($"{personne1.Nom} a couru 2 km et a maintenant {personne1.energy} d'énergie.");
            //personne2.marcher(personne2, 3);
            //Console.WriteLine($"{personne2.Nom} a marché 3 km et a maintenant {personne2.energy} d'énergie.");
            //personne1.manger(personne1, quantite);
            //Console.WriteLine($"{personne1.Nom} a mangé et a maintenant {personne1.energy} d'énergie.");
        }
    }
}