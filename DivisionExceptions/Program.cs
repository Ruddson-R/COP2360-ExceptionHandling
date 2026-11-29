using System;

namespace DivisionExceptions
{
    class Program
    {
        static void Main(string[] args)
        {
            string again = "y";

            Console.WriteLine("=== Division with Exception Handling ===");

            // keep going until the user says no so we can test a bunch of inputs
            while (again.ToLower() == "y")
            {
                Console.Write("\nEnter the first number: ");
                string input1 = Console.ReadLine();

                Console.Write("Enter the second number: ");
                string input2 = Console.ReadLine();

                ConvertAndDivide(input1, input2);

                Console.Write("\nTry again? (y/n): ");
                again = Console.ReadLine();
            }

            Console.WriteLine("Goodbye!");
        }

        // takes two strings, converts them to ints, and divides them
        // all the exception handling happens in here
        static void ConvertAndDivide(string input1, string input2)
        {
            try
            {
                int num1 = Convert.ToInt32(input1);
                int num2 = Convert.ToInt32(input2);

                int result = Divide(num1, num2);
                Console.WriteLine("Result: " + num1 + " / " + num2 + " = " + result);
            }
            catch (FormatException ex)
            {
                // happens when the input isn't a whole number, like "abc" or "4.5"
                Console.WriteLine("Error: Please enter whole numbers only.");
                Console.WriteLine("  You entered: \"" + input1 + "\" and \"" + input2 + "\"");
                LogError(ex);
            }
            catch (DivideByZeroException ex)
            {
                // happens when the second number is 0
                Console.WriteLine("Error: You can't divide by zero.");
                LogError(ex);
            }
            catch (OverflowException ex)
            {
                // happens when the number is too big or too small to fit in an int
                Console.WriteLine("Error: That number is too large or too small.");
                Console.WriteLine("  Numbers have to be between " + int.MinValue + " and " + int.MaxValue + ".");
                LogError(ex);
            }
            catch (Exception ex)
            {
                // catches anything else we didn't plan for
                Console.WriteLine("An unexpected error happened.");
                LogError(ex);
            }
            finally
            {
                // this runs no matter what, even if there was an error
                Console.WriteLine("(Finished trying to divide.)");
            }
        }

        // does the actual division
        static int Divide(int a, int b)
        {
            return a / b;
        }

        // prints more details about the exception to help with debugging
        static void LogError(Exception ex)
        {
            Console.WriteLine("  [Log] Exception type: " + ex.GetType().Name);
            Console.WriteLine("  [Log] Message: " + ex.Message);
            Console.WriteLine("  [Log] Time: " + DateTime.Now);
        }

        // NOTE (step 4): without the try-catch, calling
        // Divide(Convert.ToInt32(input1), Convert.ToInt32(input2)) directly
        // and typing "abc" or 0 makes the program crash with an unhandled
        // exception and close, so that's why the try-catch is needed.
    }
}
