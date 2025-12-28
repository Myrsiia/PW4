using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    public class ArithmeticSequence : Sequence
    {
        public double FirstTerm { get; private set; }
        public double Difference { get; private set; }

        public ArithmeticSequence(string name, double firstTerm, double difference)
        {
            Name = name;
            FirstTerm = firstTerm;
            Difference = difference;
        }

        public override double GetElement(int n)
        {
            if (n <= 0) return 0;
            return FirstTerm + (n - 1) * Difference;
        }

        public override double GetSum(int n)
        {
            if (n <= 0) return 0;
            return (2 * FirstTerm + (n - 1) * Difference) * n / 2;
        }

        public override string GetInfo()
        {
            return $"Арифметична послідовність '{Name}': a1 = {FirstTerm}, d = {Difference}";
        }
    }
}
