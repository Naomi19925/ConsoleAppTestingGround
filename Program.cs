namespace ConsoleAppTestingGround
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number");
            string input = Console.ReadLine();

            int value;
            bool ok = int.TryParse(input, out value);

            if (!ok)
            {
                Console.WriteLine("low number");
            }
            else if (value >=10)
            {
                Console.WriteLine("high number");
            }
            else
            {
                Console.WriteLine("invalide input");
            }
        }
    }
}
