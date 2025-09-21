using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binding.ExampleEmployee
{
    internal class FullTimeEmployee : Employee
    {

        public decimal Salary { get; set; }

        public FullTimeEmployee(int id, string? name, decimal salary)
        {
            Id = id;
            Name = name;
            Salary = salary;
        }


        //Overriding the base class method
        public override void GetEmployeeData()
        {
                
            Console.WriteLine($"Employee Id: {Id}, Employee Name: {Name}, Employee Type: Full Time Employee, Salary: {Salary:c}");
        }




        public new void GetEmployeeType()
        {
            Console.WriteLine("Full Time Employee");
        }
    }

}