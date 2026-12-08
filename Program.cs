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

            Console.WriteLine("Шаг 5. Выход сразу из двух циклов:");

            int[,] table =
            {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };

            int need = 5;
            bool enough = false;

            for (int row = 0; row < 3 && !enough; row++)
            {
                for (int column = 0; column < 3; column++)
                {
                    if (table[row, column] == need)
                    {
                        Console.WriteLine($"Нашли {need}: строка {row + 1}, столбец {column + 1}");
                        enough = true;
                        break;
                    }
                }
            }
            Console.WriteLine();

            Console.WriteLine("Задача А. Индекс искомого числа:");

            int[] searchArray = { 10, 20, 30, 40, 50 };
            int searchTarget = 30;
            int searchIndex = -1;

            for (int i = 0; i < searchArray.Length; i++)
            {
                if (searchArray[i] == searchTarget)
                {
                    searchIndex = i;
                    break;
                }
            }

            if (searchIndex >= 0)
            {
                Console.WriteLine($"Индекс: {searchIndex}");
            }
            else
            {
                Console.WriteLine("Число не найдено");
            }
            Console.WriteLine();

            Console.WriteLine("Задача В. Сумма чётных чисел:");

            int[] mixed = { 1, 2, 3, 4, 5, 6, 7, 8 };
            int evenSum = 0;

            for (int i = 0; i < mixed.Length; i++)
            {
                if (mixed[i] % 2 != 0)
                {
                    continue;
                }

                evenSum += mixed[i];
            }

            Console.WriteLine($"Сумма чётных: {evenSum}");
            Console.WriteLine();

            Console.WriteLine("Индивидуальный вариант:");

            Console.Write("Введите свою фамилию: ");
            string surname = Console.ReadLine()!.Trim();

            if (string.IsNullOrEmpty(surname))
            {
                Console.WriteLine("Фамилия не введена. Завершение работы.");
                return;
            }

            Random rnd = new(surname.Sum(c => c) + DateTime.Now.DayOfYear);

            var assigned = Enumerable.Range(1, 10)
                .OrderBy(_ => rnd.Next())
                .Take(2)
                .OrderBy(x => x)
                .ToList();

            Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");
            Console.WriteLine();

            RunVariant(assigned[0]);
            RunVariant(assigned[1]);

            Console.WriteLine("Дополнительное задание. Пара чисел с заданной суммой:");
            FindPair();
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

        static void RunVariant(int number)
        {
            switch (number)
            {
                case 1:
                    Variant1();
                    break;
                case 2:
                    Variant2();
                    break;
                case 3:
                    Variant3();
                    break;
                case 4:
                    Variant4();
                    break;
                case 5:
                    Variant5();
                    break;
                case 6:
                    Variant6();
                    break;
                case 7:
                    Variant7();
                    break;
                case 8:
                    Variant8();
                    break;
                case 9:
                    Variant9();
                    break;
                case 10:
                    Variant10();
                    break;
            }
        }

        static void Variant1()
        {
            Console.WriteLine("Вариант 1. Первое отрицательное число:");

            int[] values = { 5, 8, -3, 4, -7 };
            int index = -1;

            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] < 0)
                {
                    index = i;
                    break;
                }
            }

            if (index >= 0)
            {
                Console.WriteLine($"Индекс: {index}");
            }
            else
            {
                Console.WriteLine("Не найдено");
            }

            Console.WriteLine();
        }

        static void Variant2()
        {
            Console.WriteLine("Вариант 2. Проверка чисел на простоту:");

            while (true)
            {
                Console.Write("Введите число (0 — завершить): ");
                int number = int.Parse(Console.ReadLine() ?? "");

                if (number == 0)
                {
                    break;
                }

                if (CheckPrime(number))
                {
                    Console.WriteLine($"{number} — простое");
                }
                else
                {
                    Console.WriteLine($"{number} — не простое");
                }
            }

            Console.WriteLine();
        }

        static void Variant3()
        {
            Console.WriteLine("Вариант 3. Сумма без кратных трём:");

            int[] values = { 3, 5, 9, 4, 12, 7 };
            int sum = 0;

            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] % 3 == 0)
                {
                    continue;
                }

                sum += values[i];
            }

            Console.WriteLine($"Сумма: {sum}");
            Console.WriteLine();
        }

        static void Variant4()
        {
            Console.WriteLine("Вариант 4. Поиск дубликатов:");

            int[] values = { 1, 2, 3, 2, 4 };
            bool found = false;

            for (int i = 0; i < values.Length && !found; i++)
            {
                for (int j = i + 1; j < values.Length; j++)
                {
                    if (values[i] == values[j])
                    {
                        Console.WriteLine($"Пара: {i} и {j}");
                        found = true;
                        break;
                    }
                }
            }

            if (!found)
            {
                Console.WriteLine("Дубликатов нет");
            }

            Console.WriteLine();
        }

        static void Variant5()
        {
            Console.WriteLine("Вариант 5. Первое число, кратное 2 и 3:");

            for (int number = 1; number <= 100; number++)
            {
                if (number % 2 == 0 && number % 3 == 0)
                {
                    Console.WriteLine($"Найдено: {number}");
                    break;
                }
            }

            Console.WriteLine();
        }

        static void Variant6()
        {
            Console.WriteLine("Вариант 6. Проверка на отсортированность:");

            int[] values = { 1, 3, 5, 4, 8 };
            bool sorted = true;

            for (int i = 0; i < values.Length - 1; i++)
            {
                if (values[i] > values[i + 1])
                {
                    sorted = false;
                    break;
                }
            }

            if (sorted)
            {
                Console.WriteLine("Массив отсортирован");
            }
            else
            {
                Console.WriteLine("Массив не отсортирован");
            }

            Console.WriteLine();
        }

        static void Variant7()
        {
            Console.WriteLine("Вариант 7. Положительные до первого отрицательного:");

            int[] values = { 3, 7, 2, 0, -5, 9 };
            int count = 0;

            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] < 0)
                {
                    break;
                }

                count++;
            }

            Console.WriteLine($"Положительных подряд: {count}");
            Console.WriteLine();
        }

        static void Variant8()
        {
            Console.WriteLine("Вариант 8. Общий элемент двух массивов:");

            int[] first = { 1, 4, 7, 9 };
            int[] second = { 2, 5, 9, 11 };
            int common = 0;
            bool found = false;

            for (int i = 0; i < first.Length && !found; i++)
            {
                for (int j = 0; j < second.Length; j++)
                {
                    if (first[i] == second[j])
                    {
                        common = first[i];
                        found = true;
                        break;
                    }
                }
            }

            if (found)
            {
                Console.WriteLine($"Общий элемент: {common}");
            }
            else
            {
                Console.WriteLine("Общих элементов нет");
            }

            Console.WriteLine();
        }

        static void Variant9()
        {
            Console.WriteLine("Вариант 9. Проверка слова на палиндром:");

            string word = "шалаш";
            bool palindrome = true;

            for (int i = 0; i < word.Length / 2; i++)
            {
                if (word[i] != word[word.Length - 1 - i])
                {
                    palindrome = false;
                    break;
                }
            }

            if (palindrome)
            {
                Console.WriteLine("Палиндром");
            }
            else
            {
                Console.WriteLine("Не палиндром");
            }

            Console.WriteLine();
        }

        static void Variant10()
        {
            Console.WriteLine("Вариант 10. Число Фибоначчи больше порога:");

            int threshold = 100;
            int previous = 1;
            int current = 1;

            while (current <= threshold)
            {
                int next = previous + current;
                previous = current;
                current = next;
            }

            Console.WriteLine($"Первое число больше {threshold}: {current}");
            Console.WriteLine();
        }

        static void FindPair()
        {
            int[] values = { 2, 7, 11, 15, 4 };
            int target = 9;
            bool found = false;

            for (int i = 0; i < values.Length && !found; i++)
            {
                for (int j = i + 1; j < values.Length; j++)
                {
                    if (values[i] + values[j] == target)
                    {
                        Console.WriteLine($"Пара: индексы {i} и {j} ({values[i]} + {values[j]})");
                        found = true;
                        break;
                    }
                }
            }

            if (!found)
            {
                Console.WriteLine("Пара не найдена");
            }
        }
    }
}
