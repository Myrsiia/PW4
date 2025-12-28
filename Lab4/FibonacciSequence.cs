using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    public class FibonacciSequence : Sequence
    {
        public FibonacciSequence(string name)
        {
            Name = name;
        }

        public override double GetElement(int n)
        {
            if (n <= 0) return 0;
            if (n == 1 || n == 2) return 1;

            double a = 1, b = 1, c = 0;
            for (int i = 3; i <= n; i++)
            {
                c = a + b;
                a = b;
                b = c;
            }
            return b;
        }

        public override double GetSum(int n)
        {
            if (n <= 0) return 0;

            double sum = 0;
            for (int i = 1; i <= n; i++)
            {
                sum += GetElement(i);
            }
            return sum;
        }

        public override string GetInfo()
        {
            return $"Послідовність Фібоначчі '{Name}'";
        }
    }
}
