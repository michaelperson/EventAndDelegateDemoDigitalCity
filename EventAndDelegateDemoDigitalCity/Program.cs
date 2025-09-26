// See https://aka.ms/new-console-template for more information
using EventAndDelegateDemoDigitalCity;

Console.WriteLine("Hello, World!");


Auditeur auditeur = new Auditeur()
{
    Nom = "Mikelkel"
};
auditeur.sendAge += affichageAge;
Radio radio = new Radio(auditeur);
radio.Nom = "Digital Radio";

auditeur.AllumerLaRadio();
auditeur.AllumerLaRadio();

//auditeur.envoyerInformation("Je suis pas un auditeur"); impossible car Event et non plus simple delegate


auditeur.RienAvoir();
auditeur.CalculerAge();
void affichageAge(int age)
{
    Console.WriteLine($"Tu as {age} ans");
}


