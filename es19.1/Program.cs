// See https://aka.ms/new-console-template for more information
using System.Collections;

ArrayList nomi = new ArrayList();
string nuovoNome = "q";
while (nuovoNome != "")
{
    nuovoNome = Console.ReadLine();
    if (nuovoNome != "")
    {
        nomi.Add(nuovoNome);
    }
}
Console.WriteLine($"{nomi.Count}");
foreach (string nome in nomi)
{
    Console.WriteLine($"{nome} ");
}
