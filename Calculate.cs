using System;
using System.Collections.Generic;// This class contains static methods for basic arithmetic operations and a static variable to store results
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Static_Members
{// This class contains static methods for basic arithmetic operations and a static variable to store results
    internal class Calculate
    {
        public static float result = 0.0f;

        static Calculate()
        {
            result = 0.0f;
        }

        public static int Add(int x, int y)
        {
              return  x + y;

        }



        public static int Sub(int x, int y)
        {
            return x - y;


        }






        public static int Moltiply(int x, int y)
        {
            return x * y;

        }

        // This method performs division and returns the result as an integer
        public static int Div(int x, int y)
        {
            return x / y;

        }
       
    }
}
