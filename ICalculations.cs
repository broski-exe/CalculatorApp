using System;
using System.Collections.Generic;
using System.Text;

namespace CalculatorApp
{
    internal interface ICalculations
    {
        
        double Add(params double[] values);
        double Subtract(params double[] values);

        double Multiply(params double[] values);

        double Divide(params double[] values);


    }

   
    internal class BasicMath : ICalculations
    {
        public double Add(params double[] values)
        {
            double sum = 0;
            foreach (double i in values)
            {
                sum += i;
            }
            return sum;

        }

        public double Subtract(params double[] values)
        {
            double sum = values[0];

            for (int i = 1; i < values.Length; i++)
            {
                sum = sum - values[i];
            }
            return sum;

        }
        public double Multiply(params double[] values)
        {
            double sum = values[0];
            foreach (double i in values)
            {
                sum = values[0] * values[1];
            }
            return sum;
        }
        public double Divide(params double[] values)

        {
            double sum = values[0];
            for (int i = 1; i < values.Length; i++)
            {
                sum = sum / values[1];
                if (values[i] == 0)
                {
                    throw new DivideByZeroException("Cannot divide by zero.");
                }

            }
            return sum;
        }

       


    }

}


