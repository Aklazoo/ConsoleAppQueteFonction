namespace ConsoleAppQueteFonction
{
    internal class Program
    {
        static int ExperienceRequise(int niveau)
        {
            return 20 * niveau * niveau + 30 * niveau + 50;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Niveau à atteindre : ");
            int niveau = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Pour atteindre le niveau {0}, il faut {1} XP.", niveau, ExperienceRequise(niveau));
        }
    }
}
