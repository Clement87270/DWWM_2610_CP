namespace ConsoleApp1
{
    internal class Program
    {   static bool anneeBisextile(int annee)
        {
            bool bissextile;
            if (annee % 400 == 0 || (annee % 4 == 0 && annee % 100 != 0))
            {
                bissextile=true;
            }
            else
            {
                bissextile=false;
            }
            return bissextile;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("quelle année");
            int annee = int.Parse(Console.ReadLine());

            if (anneeBisextile(annee) == true)
            {
                Console.WriteLine("l'année est bissextile");
            }
            else
            {
                Console.WriteLine("l'année est pas bissextile");
            }
        }
    }
}
