namespace assurance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int point = 0;

            Console.WriteLine("Quel est votre age?");
            int age = int.Parse(Console.ReadLine());

            if (age >= 25)
            {
                point++;
            }

            Console.WriteLine("depuis quand avez vous votre permis?");
            int permis = int.Parse(Console.ReadLine());
            if (permis >= 2)
            {
                point++;
            }

            Console.WriteLine("combien avez vous eu d'accident?");
            int accident = int.Parse(Console.ReadLine());

            point = point - accident;

            Console.WriteLine("depuis combien de temps êtes vous assuré?");
            int assu = int.Parse(Console.ReadLine());
            if (assu >= 5)
            {
                point++;
            }
            string couleur = "";
            if (point == 0)
            {
                couleur = "orange";
            }
            else if (point == 1)
            {
                couleur = "rouge";
            }
            else if(point == 2)
            {
                couleur = "vert";
            }
            else if (point == 3)
            {
                couleur = "bleu";
            }
            else if (point < 0)
            {
                couleur = "refusé";
            }
            Console.WriteLine(couleur);
        }
    }
}
