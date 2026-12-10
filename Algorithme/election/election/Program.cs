namespace election
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] tableauScore = new int[4];
            for(int i = 0; i < 4; i++)
            {
                Console.WriteLine($"pour le candidat  { i + 1}  rentrez son score");
                tableauScore[i] = int.Parse(Console.ReadLine());
            }
            if (tableauScore[0] >50)
            {
                Console.WriteLine("élu");
            }
            else if (tableauScore[0] < 12.5)
            {
                Console.WriteLine("battu");
            }
            else
            {
                
                if (tableauScore[0] > tableauScore[1]&& tableauScore[0] > tableauScore[2]&& tableauScore[0] > tableauScore[3])
                {
                    Console.WriteLine("ballotage favorable");
                }
                else
                {
                    Console.WriteLine("ballottage défavorable");
                }
            }
        }
    }
}
