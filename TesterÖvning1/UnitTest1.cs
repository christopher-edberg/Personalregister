using Personalregister;

namespace TesterÖvning1
{
    public class UnitTest1
    {
        [Fact]
        public void EmployeeAddDefault()
        {
            Employee e = new Employee("Billy",0);

            Assert.Equal(e.Name, "Billy");
            Assert.Equal(e.Id, 0);
            Assert.Equal(e.Position, "Anställd");
            Assert.Equal(e.Salary, 25000);

        }
        [Fact]
        public void AddEmployeeToCompany()
        {
            Company c = new Company("Hello world!");
            Employee e = new Employee("Billy", c.NextId, "Kungen", 1500000);
            c.AddEmployee(e);
            c.addEmployee("Robin", "tjänare", 20);
            List<Employee> list = c.Employees;
            Assert.Equal(list[0].Name, "Billy");
            Assert.Equal(list[0].Id, c.NextId-2);
            Assert.Equal(list[0].Position, "Kungen");
            Assert.Equal(list[0].Salary, 1500000);
        }
        [Fact]
        public void EditEmployee()
        {
            Company c = new Company("Hello world!");
            Employee e = new Employee("Billy", c.NextId, "Kungen", 1500000);
            c.AddEmployee(e);
            Employee.editE(e, "Bolly", "Abdikerat", 20);
            List<Employee> list = c.Employees;
            Assert.Equal(list[0].Name, "Bolly");
            Assert.Equal(list[0].Id, c.NextId - 1);
            Assert.Equal(list[0].Position, "Abdikerat");
            Assert.Equal(list[0].Salary, 20);
        }

    }
}
