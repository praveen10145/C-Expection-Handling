
using System;
using System.IO;

namespace ExceptionHandling
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SYSTEM EXCEPTION HANDLING ===");

            // 1. IOException
            Console.WriteLine("\n1. IOException Example:");

            try
            {
                string content = File.ReadAllText("abc.txt");
                Console.WriteLine(content);
            }
            catch (IOException ex)
            {
                Console.WriteLine("IOException caught: " + ex.Message);
            }

            // 2. IndexOutOfRangeException
            Console.WriteLine("\n2. IndexOutOfRangeException Example:");

            try
            {
                int[] numbers = { 10, 20, 30 };
                Console.WriteLine(numbers[5]);
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine("IndexOutOfRangeException caught: " + ex.Message);
            }

            // 3. ArrayTypeMismatchException
            Console.WriteLine("\n3. ArrayTypeMismatchException Example:");

            try
            {
                string[] stringArray = new string[3];
                object[] objArray = stringArray;
                objArray[0] = 100;
            }
            catch (ArrayTypeMismatchException ex)
            {
                Console.WriteLine("ArrayTypeMismatchException caught: " + ex.Message);
            }

            // 4. NullReferenceException
            Console.WriteLine("\n4. NullReferenceException Example:");

            try
            {
                string name = null;
                Console.WriteLine(name.ToLower());
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine("NullReferenceException caught: " + ex.Message);
            }

            // 5. DivideByZeroException
            Console.WriteLine("\n5. DivideByZeroException Example:");

            try
            {
                int a = 10;
                int b = 0;
                int result = a / b;
                Console.WriteLine(result);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("DivideByZeroException caught: " + ex.Message);
            }

            // 6. InvalidCastException
            Console.WriteLine("\n6. InvalidCastException Example:");

            try
            {
                object obj = "Hello";
                int number = (int)obj;
                Console.WriteLine(number);
            }
            catch (InvalidCastException ex)
            {
                Console.WriteLine("InvalidCastException caught: " + ex.Message);
            }

            finally
            {
                Console.WriteLine("\nFinally block executed.");
            }

            Console.WriteLine("\nProgram completed successfully!");
            Console.ReadLine();
        }
    }
}
