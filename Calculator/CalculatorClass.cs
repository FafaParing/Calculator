using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    public delegate T Formula<T>(T arg1, T arg2);
    class CalculatorClass
    {
        public Formula<double> formula;

        public double GetSum(double a, double b)
        {
            return a + b;
        }
        public double GetDifference(double a, double b)
        {
            return a - b;
        }
        public double GetProduct(double a, double b)
        {
            return a * b;
        }
        public double GetQuotient(double a, double b)
        {
            if (b == 0)
            {
                return double.NaN; //para hindi mag crash pag nag divide sa 0
            }
            return a / b;
        }

        private event Formula<double> calculateEvent;
        public event Formula<double> CalculateEvent
        {
            add
            {
                Console.WriteLine("Added the Delegate");
                calculateEvent += value;
            }
            remove
            {
                Console.WriteLine("Removed the Delegate");
                calculateEvent -= value;
            }
        }
    }
}
