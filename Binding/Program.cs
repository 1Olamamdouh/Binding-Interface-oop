using Binding.ExampleEmployee;
using Binding.QuestionBinding;
using System;
using System.Drawing;
using static System.Net.Mime.MediaTypeNames;
using Rectangle = Binding.QuestionBinding.Rectangle;

namespace Binding
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //FullTimeEmployee fullTimeEmployee = new FullTimeEmployee(1, "John Doe", 60000m);
            //fullTimeEmployee.GetEmployeeType();
            //fullTimeEmployee.GetEmployeeData();

            //Console.WriteLine("=================================================================");

            //Employee emp = fullTimeEmployee;
            //emp.GetEmployeeType();
            //emp.GetEmployeeData();

            //Console.WriteLine("=================================================================");

            //PartTimeEmployee partTimeEmployee = new PartTimeEmployee(2, "Jane Smith", 3000m, 80);   
            //partTimeEmployee.GetEmployeeType();
            //partTimeEmployee.GetEmployeeData();

            //Console.WriteLine("=================================================================");

            //Question 01:
            //Define an interface named IShape with a property Area and a method 
            //DisplayShapeInfo.Create two interfaces, ICircle and IRectangle, that inherit 
            //from IShape.Implement these interfaces in classes Circle and Rectangle. Test
            //your implementation by 
            //creating instances of both classes and displaying their shape information.




            // Circle
            Circle circle = new Circle { Radius = 5 };
            circle.DisplayShapeInfo(); //78.54

            Circle circle1 = new Circle { Radius = 7 };
            circle1.DisplayShapeInfo(); //153.94



            // Rectangle
            Rectangle rectangle = new Rectangle { Width = 4, Height = 6 };
            rectangle.DisplayShapeInfo(); //24

            Rectangle rectangle1 = new Rectangle { Width = 5, Height = 8 }; 
            rectangle1.DisplayShapeInfo(); //40







        }
    }
}
