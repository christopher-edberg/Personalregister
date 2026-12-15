using System;
using System.Collections.Generic;
using System.Text;

namespace Personalregister
{
    public class Employee
    {
        private int id = 0;
        public int Id {  get { return id; } }
        private string name;
        public string Name { get { return name; } }
        private string position;
        public string Position { get { return position; } }
        private int? salary;
        public int? Salary { get { return salary; } }
        public Employee(string name, int id, string position = "Anställd", int? salary = 25000 )
        {
            if (string.IsNullOrEmpty(position)) position = "Anställd";
            if (salary == null) salary = 25000;
            this.name = name;
            this.position = position;
            this.salary = salary;
            this.id = id;
        }


        public static void editE(Employee e,string newName, string newPos, int? newSal)
        {
            if (!string.IsNullOrEmpty(newPos)) e.position = newPos; ;
            if (newSal != null) e.salary = newSal;
            if (!string.IsNullOrEmpty(newName)) e.name = newName;

        }
    }
}
