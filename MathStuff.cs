using System;

namespace MainMethodAssignment
{
    class MathStuff
    {
        // takes an int and does math
        public int DoMath(int num)
        {
            return num + 5;
        }

        // same name, but takes a decimal
        public int DoMath(decimal num)
        {
            // decimal math, then turn it into an int
            decimal answer = num * 2;
            return Convert.ToInt32(answer);
        }

        // same name, but takes a string
        public int DoMath(string num)
        {
            // try to turn the string into an int
            int converted = Convert.ToInt32(num);

            // different math operation
            return converted - 3;
        }
    }
}
