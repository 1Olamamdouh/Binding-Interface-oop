using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binding.QuestionBinding
{
    public interface IShape
    {
        double Area { get; }                // خاصية لعرض المساحة
        void DisplayShapeInfo();            // ميثود لعرض معلومات الشكل
    }
}
