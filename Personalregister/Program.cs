namespace Personalregister
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Skriv in namnet på företaget:");
            string name = Console.ReadLine();
            while (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Företaget måste ha ett namn!");
                name = Console.ReadLine();
            }
            Company company = new Company(name);

            bool active = true;
            while (active)
            {
                Utils.printMenu();
                string choice = Console.ReadLine();
                active = Utils.choice(choice,company);
                
            }

        }
    }
}
