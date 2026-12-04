namespace dateValide
{
    internal class Program
    {
        static bool DateValide (int annee,int mois, int jour)
        {
            static bool AnneeBisextile(int annee)
            {
                bool bissextile;
                if (annee % 400 == 0 || (annee % 4 == 0 && annee % 100 != 0))
                {
                    bissextile = true;
                }
                else
                {
                    bissextile = false;
                }
                return bissextile;
            }
            
            if (mois <= 0 || mois > 12||jour<=0||jour>31)
            {
                return false;
            }
            else if(mois==2||mois==4||mois==6||mois==9||mois==11)
            {
                if (jour == 31)
                {
                    return false;
                }
                else if(mois==2)
                {
                    if (jour == 30)
                    {
                        return false;
                    }
                    else if (jour == 29)
                    {
                        if (!AnneeBisextile(annee))
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }
        static int chiffreValide(string question)
        {
            bool estChiffreValide;
            int chiffre;
            do
            {
                Console.WriteLine(question);
                estChiffreValide = int.TryParse(Console.ReadLine(), out chiffre);
            } while (!estChiffreValide);
            return chiffre;
        }
        static void Main(string[] args)
        {
            int jour =chiffreValide("rentrez le jour");
            int mois = chiffreValide("rentrez le mois");
            int annee = chiffreValide("rentrez l'année");

            if (DateValide(annee, jour, mois))
            {
                Console.WriteLine("la date est valide");
            }


        }
    }
}
