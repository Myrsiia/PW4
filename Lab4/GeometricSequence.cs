using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    public class GeometricSequence : Sequence
    {
        public double FirstTerm { get; private set; }
        public double Ratio { get; private set; }

        public GeometricSequence(string name, double firstTerm, double ratio)
        {
            Name = name;
            FirstTerm = firstTerm;
            Ratio = ratio;
        }

        public override double GetElement(int n)
        {
            if (n <= 0) return 0;
            if (Ratio == 1) return FirstTerm;
            return FirstTerm * Math.Pow(Ratio, n - 1);
        }

        public override double GetSum(int n)
        {
            if (n <= 0) return 0;
            if (Ratio == 1) return FirstTerm * n;
            return FirstTerm * (1 - Math.Pow(Ratio, n)) / (1 - Ratio);
        }

        public override string GetInfo()
        {
            return $"Геометрична послідовність '{Name}': b1 = {FirstTerm}, q = {Ratio}";
        }
    }
}
