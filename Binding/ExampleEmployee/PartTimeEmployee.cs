using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binding.ExampleEmployee
{
    internal class PartTimeEmployee : Employee
    {


        public decimal MonthlyRate { get; set; }
        public int CountOfHours { get; set; }


        public PartTimeEmployee(int id, string name, decimal monthlyRate, int countOfHours) 
        {
            Id = id;
            Name = name;
            MonthlyRate = monthlyRate;
            CountOfHours = countOfHours;
        }

      public override void GetEmployeeData()
        {
            base.GetEmployeeData();
            Console.WriteLine($"Employee Monthly Rate: {MonthlyRate:c}, Count Of Hours: {CountOfHours}");

        }






    }
}
