using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    public abstract class Sequence
    {
        public string Name { get; protected set; }

        public abstract double GetElement(int n);
        public abstract double GetSum(int n);
        public abstract string GetInfo();

        public virtual string GetFirstNElements(int n)
        {
            var result = "";
            for (int i = 1; i <= n; i++)
            {
                if (i > 1)
                {
                    result += ", ";
                }
                result += GetElement(i);
            }
            return result;
        }

    }
}
