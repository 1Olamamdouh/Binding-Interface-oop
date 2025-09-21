using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binding.QuestionBinding
{
    public class Rectangle : IRectangle
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public double Area => Width * Height;             // مساحة المستطيل = طول × عرض

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Rectangle => Width: {Width}, Height: {Height}, Area: {Area}");
        }
    }
    
}
