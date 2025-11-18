using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    internal class ParameterDemo
    {
        // Method using ref parameter that increases value by 10
        public void Increase(ref int number)
        {
            number += 10;
        }

        // Method using out parameter that assigns full name
        public void GetFullName(out string fullname)
        {
            fullname = "Punya Kumari Tamang";
        }

        // Method using params that sums all numbers
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum;
        }
    }
}
