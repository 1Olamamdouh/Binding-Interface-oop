using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Binding.ExampleEmployee
{
    internal class Employee
    {
     
        //Properties
        public int Id { get; set; }
        public string? Name { get; set; }


        //Non-Virtual Method 
        public void GetEmployeeType()
        {
            Console.WriteLine("Employee");
        }

        //Marked virtual to Method 
        public virtual void GetEmployeeData()
        {
        
            Console.Write($"Employee Id: {Id}, Employee Name: {Name}");

        }





    }
}
