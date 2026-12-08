using System;
using System.Linq;

namespace Lab11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Шаг 1. Линейный поиск с флагом:");

            int[] numbers = { 4, 8, 15, 16, 23, 42 };
            int target = 16;
            bool found = false;
            int foundIndex = -1;

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == target)
                {
                    found = true;
                    foundIndex = i;
                    break;
                }
            }

            if (found)
            {
                Console.WriteLine($"Число {target} найдено, индекс {foundIndex}");
            }
            else
            {
                Console.WriteLine($"Число {target} не найдено");
            }
            Console.WriteLine();

            Console.WriteLine("Шаг 2. Проверка числа на простоту:");

            int variant = 17;
            bool isPrime = CheckPrime(variant);

            if (isPrime)
            {
                Console.WriteLine($"{variant} — простое число");
            }
            else
            {
                Console.WriteLine($"{variant} — не простое число");
            }
            Console.WriteLine();
        }

        static bool CheckPrime(int number)
        {
            if (number < 2)
            {
                return false;
            }

            for (int divisor = 2; divisor < number; divisor++)
            {
                if (number % divisor == 0)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
