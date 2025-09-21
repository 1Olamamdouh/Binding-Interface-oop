using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binding.QuestionBinding
{
    public class Circle : ICircle
    {
        public double Radius { get; set; }

        public double Area => Math.PI * Radius * Radius;   // مساحة الدائرة = πr²

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Circle => Radius: {Radius}, Area: {Area:F2}");
        }
    }
}