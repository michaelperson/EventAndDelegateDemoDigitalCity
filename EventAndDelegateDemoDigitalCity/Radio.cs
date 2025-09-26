using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventAndDelegateDemoDigitalCity
{
    internal class Radio
    {
        

        public Radio(Auditeur auditeur)
        {
            auditeur.envoyerInformation += Reception;
            auditeur.sendAge += recupAge;
        }

        private void recupAge(int age)
        {
           if(age>=18)
            {
                Console.WriteLine("Version Adulte Activée");
            }
        }

        private void Reception(string lol)
        {
            Console.WriteLine(lol);
            Console.WriteLine(Emettre());
        }

        public string Nom { get;set; }

        private string Emettre()
        {
            return "Bienvenue sur Radio Digital";
        }
    }
}
