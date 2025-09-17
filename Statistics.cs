using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_3
{
    internal class Statistics
    {
        public double Average(int[] numbers)
        {
            return Math.Round (numbers.Average(),2);
        }
        public double Average(double[] numbers)
        {
            return Math.Round(numbers.Average(),2);
        }
        public int Max(int[] numbers)
        {
            return numbers.Max(x => x);
        }
        public double Max(double[] numbers)
        {
            return numbers.Max(x => x);
        }
        public int Min(int[] numbers)
        {
            return numbers.Min(x => x);
        }
        public double Min(double[] numbers)
        {
            return numbers.Min(x => x);
        }
    }
}
