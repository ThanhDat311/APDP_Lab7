using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_OCP
{
    public class Rhombus:IShape
    {
        public string ShapeName => "Rhombus";

        public double Diagonal1 { get; set; }
        public double Diagonal2 { get; set; }

        public Rhombus(double diagonal1, double diagonal2)
        {
            Diagonal1 = diagonal1;
            Diagonal2 = diagonal2;
        }

        public double Area() => (Diagonal1 * Diagonal2) / 2;
    }
}
