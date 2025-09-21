using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binding.QuestionBinding
{
    public interface IRectangle : IShape
    {
        double Width { get; set; }          // العرض
        double Height { get; set; }         // الطول
    }
}
