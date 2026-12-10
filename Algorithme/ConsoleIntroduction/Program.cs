// See https://aka.ms/new-console-template for more information
Console.WriteLine("rentrez votre prénon");
string prenom = Console.ReadLine();
Console.WriteLine("rentrez votre age");
int age = int.Parse(Console.ReadLine());
string reponse;
string Age;
if (age>=0)
{
     Age = "vous etes majeur";
    Console.WriteLine("quelle est votre ville de résidence");
    reponse = Console.ReadLine();
}
else
{
     Age = "vous etes mineur";
    Console.WriteLine("quelle est votre couleur préférée");
    reponse = Console.ReadLine();
}

Console.WriteLine(prenom +" vous avez " + age + " ans. " + Age + " " + reponse);


