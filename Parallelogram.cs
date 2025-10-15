using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_OCP
{
    public class Parallelogram:IShape
    {
        public string ShapeName => "Parallelogram";

        public double BaseLength { get; set; }
        public double Height { get; set; }

        public Parallelogram(double baseLength, double height)
        {
            BaseLength = baseLength;
            Height = height;
        }

        public double Area() => BaseLength * Height;
    }
}
