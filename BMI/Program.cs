using System;

namespace BmiConsoleApp
{
    internal static class Program
    {
        public static void Main()
        {
            double weight = InputValidator.ReadPositiveDouble("Введите вес в килограммах: ");
            double height = InputValidator.ReadPositiveDouble("Введите рост в метрах: ");

            double bmi = BodyMassIndexCalculator.Calculate(weight, height);
            string category = BodyMassIndexCalculator.GetCategory(bmi);

            Console.WriteLine($"ИМТ = {bmi:0.#} - {category}");
        }
    }
}