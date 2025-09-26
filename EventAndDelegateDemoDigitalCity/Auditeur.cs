using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventAndDelegateDemoDigitalCity
{
    

    public class Auditeur
    {
        //le prototype de function pouvant être exécutée
        public delegate void DelMessage(string message);
        public delegate void Majeur(int age);
        public event DelMessage envoyerInformation;
        public  Majeur sendAge;

        public string Nom { get; set; }
        
        public int Age { get { return 18; } }

        public void AllumerLaRadio()
        { 

            if (envoyerInformation != null)
            {
                envoyerInformation("J'ai allumé la radio");
                
            }
            
        }

        public void CalculerAge()
        {
            if ((sendAge !=null))
            {
                sendAge(18);
            }
            
        }

        public string RienAvoir()
        {
            return "J'ai rien à voir avec le délégué";
        }
    }
}
