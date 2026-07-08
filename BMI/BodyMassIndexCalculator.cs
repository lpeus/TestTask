using System;

namespace BmiConsoleApp
{
    public static class BodyMassIndexCalculator
    {
        private const double UnderNormalThreshold = 18.5;
        private const double NormalThreshold = 25.0;

        public static double Calculate(double weightInKilograms, double heightInMeters)
        {
            if (weightInKilograms <= 0)
                throw new ArgumentOutOfRangeException(nameof(weightInKilograms), "Вес должен быть больше нуля.");
            if (heightInMeters <= 0)
                throw new ArgumentOutOfRangeException(nameof(heightInMeters), "Рост должен быть больше нуля.");
            return weightInKilograms / (heightInMeters * heightInMeters);
        }

        public static string GetCategory(double bmi)
        {
            if (bmi < UnderNormalThreshold) return "Ниже нормального";
            if (bmi < NormalThreshold) return "Нормальный";
            return "Выше нормального";
        }
    }
}