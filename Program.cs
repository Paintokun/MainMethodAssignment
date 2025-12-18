using System;

namespace MainMethodAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // making the class so we can use the methods
            MathStuff math = new MathStuff();

            // calling the int version
            int intResult = math.DoMath(10);
            Console.WriteLine("Int result: " + intResult);

            // calling the decimal version
            int decResult = math.DoMath(12.5m);
            Console.WriteLine("Decimal result: " + decResult);

            // calling the string version (string that equals an int)
            int strResult = math.DoMath("20");
            Console.WriteLine("String result: " + strResult);

            // keeps the console open
            Console.ReadLine();
        }
    }
}
