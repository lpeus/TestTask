using System;
using System.Globalization;

namespace BmiConsoleApp
{
    public static class InputValidator
    {
        public static double ReadPositiveDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (TryParsePositiveDouble(input, out double value))
                    return value;

                Console.WriteLine("Введите корректное положительное число.");
            }
        }

        public static bool TryParsePositiveDouble(string input, out double value)
        {
            bool parsed = double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                          || double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out value);
            return parsed && value > 0;
        }
    }
}