using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace WindowsFormsApp12
{    public abstract class TFunction
    {
        public double N { get; set; }  
        public TFunction(double n)
        {
            N = n;
        }
        public abstract double Calc();
    }
    public class TRoot1 : TFunction
    {
        public TRoot1(double n) : base(n) { }

        public override double Calc()
        {
            return Math.Sqrt(N);
        }

        public override string ToString()
        {
            return $"Корень1({N})";
        }
    }
    public class TRoot2 : TFunction
    {
        public double M { get; set; } 
        public TRoot2(double n, double m) : base(n)
        {
            M = m;
        }
        public override double Calc()
        {
            return Math.Pow(N, 1.0 / M);
        }
        public override string ToString()
        {
            return $"Корень2({N}, {M})";
        }
    }
    public class TRoot3 : TFunction
    {
        public double M { get; set; } 
        public double K { get; set; }  
        public TRoot3(double n, double m, double k) : base(n)
        {
            M = m;
            K = k;
        }
        public override double Calc()
        {
            return Math.Pow(N, K / M);
        }
        public override string ToString()
        {
            return $"Корень3({N}, {M}, {K})";
        }
    }
}
