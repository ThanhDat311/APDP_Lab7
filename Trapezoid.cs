using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_OCP
{
    public class Trapezoid:IShape
    {
        public string ShapeName => "Trapezoid";
        public double Base1 { get; set; }
        public double Base2 { get; set; }

        public double Height { get; set; }

        public Trapezoid(double Base1, double Base2, double height)
        {
            this.Base1 = Base1;
            this.Base2 = Base2;
            Height = height;
        }

        public double Area() => 0.5 * (Base1 + Base2) * Height;

    }
}
