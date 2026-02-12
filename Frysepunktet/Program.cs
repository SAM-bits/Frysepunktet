namespace Frysepunktet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string temp = "";

            while (temp.ToLower() != "N")
            {
                Console.SetCursorPosition(15, 0);
                Console.WriteLine("Temperature måler \n");



                Console.Write("Indtast temperaturen = ");
                string input = Console.ReadLine();
                double frys = Convert.ToInt32(input);




                if (frys > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Temperaturen er for HØJ !\n ");
                    Console.ResetColor();
                }

                else if (frys < 0)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("temperaturen er god !\n ");
                    Console.ResetColor();
                }

                else if (frys == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Temperaturen er for ideelt  !\n ");
                    Console.ResetColor();






                }

                Console.WriteLine("For at indtast igen tryk enter eller n for at lukke systemet ned");
                temp = Console.ReadLine();
            }
        }
    }
}
