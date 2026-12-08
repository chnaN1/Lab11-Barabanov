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

            Console.WriteLine("Шаг 3. continue для пропуска элементов:");

            int[] works = { 1, 0, 1, 1, 0, 0, 1, 1 };
            int passed = 0;
            int sum = 0;

            for (int i = 0; i < works.Length; i++)
            {
                if (works[i] == 0)
                {
                    continue;
                }

                passed++;
                sum += works[i];
            }

            Console.WriteLine($"Работ сдано: {passed}");
            Console.WriteLine();

            Console.WriteLine("Шаг 4. Дубликаты в массиве:");

            int[] values = { 3, 7, 2, 7, 9, 3 };
            bool duplicateFound = false;

            for (int i = 0; i < values.Length; i++)
            {
                for (int j = i + 1; j < values.Length; j++)
                {
                    if (values[i] == values[j])
                    {
                        Console.WriteLine($"Дубликат: {values[i]} (номера {i + 1} и {j + 1})");
                        duplicateFound = true;
                        break;
                    }
                }

                if (duplicateFound)
                {
                    break;
                }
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
