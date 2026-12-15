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
            //company.DisplayEmployees();

            bool active = true;
            while (active)
            {
                Console.WriteLine("\n Vad skulle du vilja göra?");
                Console.WriteLine("1. Lägg till anställd");
                Console.WriteLine("2. Ta bort anställd via namn");
                Console.WriteLine("3. Ta bort anställd via id");
                Console.WriteLine("4. Lista anställda");
                Console.WriteLine("5. Redigera informationen angående en anställd.");
                Console.WriteLine("6. Stäng av");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Skriv in namnet på den anställde:");
                        string employeeName = Console.ReadLine();
                        if (string.IsNullOrEmpty(employeeName))
                        {
                            Console.WriteLine("Den anställde måste ha ett namn! \n \n");
                            break;
                        }
                        Console.WriteLine("Skriv in den anställdes titel eller tryck enter och ge ange defaultvärdet 'Anställd':");
                        string employeePosition = Console.ReadLine();
                        Console.WriteLine("Skriv in lönen alternativt tryck enter för default lön = 25 000:");
                        string salaryInput = Console.ReadLine();
                        int? salary;
                        if (string.IsNullOrEmpty(salaryInput)) salary = null;
                        else salary = int.Parse(salaryInput);
                        company.addEmployee(employeeName, employeePosition, salary);
                        Console.WriteLine("");
                        break;
                    case "2":
                        Console.WriteLine("Skriv in namnet på den anställde du vill ta bort:");
                        string removeName = Console.ReadLine();
                        company.removeEmployee(removeName);
                        break;
                    case "3":
                        Console.WriteLine("Skriv in id på den anställde du vill ta bort:");
                        string id = Console.ReadLine();
                        int idR;
                        if (!string.IsNullOrEmpty(id)){
                            idR = int.Parse(id);
                            company.removeEmployee(idR);
                        }
                        break;
                    case "4":
                        Console.WriteLine("");
                        company.DisplayEmployees();
                        break;
                    case "6":
                        active = false;
                        break;
                    case "5":
                        Console.WriteLine("Skriv in namnet på den anställde du vill redigera:");
                        string editName = Console.ReadLine();
                        if (string.IsNullOrEmpty(editName))
                        {
                            Console.WriteLine("Den anställde måste ha ett namn! \n \n");
                            break;
                        }
                        Console.WriteLine("Skriv in nytt namn eller tryck enter:");
                        string newName = Console.ReadLine();
                        Console.WriteLine("Skriv in ny position för den anställde eller tryck enter:");
                        string newPos = Console.ReadLine();
                        Console.WriteLine("Skriv in ny lön för den anställde eller tryck enter:");
                        string newSal = Console.ReadLine();
                        int? newSalary;
                        if (string.IsNullOrEmpty(newSal)) newSalary = null;
                        else newSalary = int.Parse(newSal);
                        company.editEmployee(editName, newName,newPos,newSalary);
                        break;
                    default:
                        Console.WriteLine("Ej korrekt input, försök igen.");
                        break;
                }
            }

        }
    }
}
