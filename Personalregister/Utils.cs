using System;
using System.Collections.Generic;
using System.Text;

namespace Personalregister
{
    public class Utils
    {


        public static string name(string context = "")
        {
            WR:
            Console.WriteLine($"Skriv in {context}namnet på den anställde:");
            string employeeName = Console.ReadLine();
            if (string.IsNullOrEmpty(employeeName) && context == "")
            {
                Console.WriteLine($"Den anställde måste ha ett namn! \n \n");
                goto WR;
            }
            return employeeName;
        }

        public static string title(string context = "")
        {
            Console.WriteLine($"Skriv in den anställdes {context}titel eller tryck enter och ge ange defaultvärdet 'Anställd':");
            string employeePosition = Console.ReadLine();
            return employeePosition;
        }
        public static string salary(string context ="")
        {
            Console.WriteLine($"Skriv in {context}lönen alternativt tryck enter för default lön = 25 000:");
            string salaryInput = Console.ReadLine();
            return salaryInput;
        }
        public static int? number(string s)
        {
            bool ok = int.TryParse(s, out int result);
            return ok ? result : null;
        }

        public static bool choice(string choice, Company company)
        {
            switch (choice)
            {
                case "1":
                    string employeeName = name();
                    string employeePosition = title();
                    int? sal = number(salary());
                    company.addEmployee(employeeName, employeePosition, sal);
                    Console.WriteLine("");
                    break;
                case "2":
                    string removeName = name();
                    company.removeEmployee(removeName);
                    break;
                case "3":
                    Console.WriteLine("Skriv in id på den anställde du vill ta bort:");
                    string id = Console.ReadLine();
                    int? idR = number(id);
                    if (idR != null)
                    {
                        company.removeEmployee(idR);
                    }
                    break;
                case "4":
                    Console.WriteLine("");
                    company.DisplayEmployees();
                    break;
                case "6":
                    return false;
                case "5":
                    string editName = name();
                    string newName = name("nytt ");
                    string newPos = title("nya ");
                    int? newSalary = number(salary("nya "));
                    company.editEmployee(editName, newName, newPos, newSalary);
                    break;
                default:
                    Console.WriteLine("Ej korrekt input, försök igen.");
                    break;
            }
            return true;
        }


        public static void printMenu()
        {
            Console.WriteLine("\n Vad skulle du vilja göra?");
            Console.WriteLine("1. Lägg till anställd");
            Console.WriteLine("2. Ta bort anställd via namn");
            Console.WriteLine("3. Ta bort anställd via id");
            Console.WriteLine("4. Lista anställda");
            Console.WriteLine("5. Redigera informationen angående en anställd.");
            Console.WriteLine("6. Stäng av");
        }
    }
}
