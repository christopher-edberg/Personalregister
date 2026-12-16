using System;
using System.Collections.Generic;
using System.Text;

namespace Personalregister
{
    public class Company
    {
        private string name;
        private int numberOfEmployees;
        private List<Employee> employees;
        public List<Employee> Employees {  get { return employees; } } 
        private int nextId = 0;

        public int NextId { get { return nextId; } }

        public Company(string name)
        {
            this.name = name;
            this.numberOfEmployees = 0;
            this.employees = new List<Employee>();
        }

        public void AddEmployee(Employee employee)
        {
            employees.Add(employee); //Själv ansvarig för att hämta Id för nästa om denna konstruktor används.
            nextId++;
            numberOfEmployees++;
        }
        public void addEmployee(string name, string position, int? salary)
        {
            Employee employee = new Employee(name, nextId++, position, salary);
            employees.Add(employee);
            numberOfEmployees++;
        }

        public void DisplayEmployees()
        {
            Console.WriteLine($"Antal anställda: {numberOfEmployees} \nAnställda: \n");
            foreach (var employee in employees)
            {
                Console.WriteLine($"Id: {employee.Id}, Namn: {employee.Name} \nPosition: {employee.Position} \nLön: {employee.Salary} \n");
            }
        }
        
        public void removeEmployee(string name)
        {
            Employee employeeToRemove = employees.Find(e => e.Name == name);
            if (employeeToRemove != null)
            {
                employees.Remove(employeeToRemove);
                numberOfEmployees--;
            }
            else
            {
                Console.WriteLine($"{name} inte hittad.");
            }
        }
        public void removeEmployee(int? id)
        {
            Employee employeeToRemove = employees.Find(e => e.Id == id);
            if (employeeToRemove != null)
            {
                employees.Remove(employeeToRemove);
                numberOfEmployees--;
            }
            else
            {
                Console.WriteLine($"anställd med ID {id} finns ej.");
            }
        }
        public void editEmployee(int id, string newName, string newPos,int newSal)
        {
            Employee employeeToEdit = employees.Find(e => e.Id == id);
            if (employeeToEdit != null)
            {
                Employee.editE(employeeToEdit, newName, newPos, newSal);
            }
            else
            {
                Console.WriteLine($"anställd med ID {id} finns ej.");
            }
        }
        public void editEmployee(string editName, string newName, string newPos, int? newSal)
        {
            Employee employeeToEdit = employees.Find(e => e.Name == editName);
            if (employeeToEdit != null)
            {
                Employee.editE(employeeToEdit, newName, newPos, newSal);
            }
            else
            {
                Console.WriteLine($"anställd med namn {editName} finns ej.");
            }
        }

    }
}
