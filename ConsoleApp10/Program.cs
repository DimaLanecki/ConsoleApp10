using System;
using System.Text;

namespace LanguageCourses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
                Console.WriteLine("=== Курси іноземних мов ===");
                Console.WriteLine("1 — довідка");
                Console.WriteLine("2 — вартість навчання залежно від кількості місяців");
                Console.WriteLine("3 — надходження коштів по групах");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowCostTable();
                        Pause();
                        break;
                    case "3":
                        ShowIncomeTable();
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До побачення.");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема: Курси іноземних мов.");
            Console.WriteLine("Сутність: слухач. Полів: 9.");
            Console.WriteLine("  номер договору  — string");
            Console.WriteLine("  прізвище        — string");
            Console.WriteLine("  мова            — string");
            Console.WriteLine("  код рівня       — int (з довідника)");
            Console.WriteLine("  група           — string");
            Console.WriteLine("  дата початку    — DateTime");
            Console.WriteLine("  оплачено місяців — int");
            Console.WriteLine("  поточний бал    — double");
        }

        // Табулювання: вартість навчання (без знижки та зі знижкою)
        static void ShowCostTable()
        {
            double from = 0.5;
            double to = 6.0;
            double step = 0.5;
            double pricePerMonth = 1200;

            Console.WriteLine($"{"Місяців",8}{"Без знижки",14}{"Зі знижкою",14}");
            for (double x = from; x <= to + 1e-9; x += step)
            {
                double full = pricePerMonth * x;
                double discounted = full * (1 - 0.02 * x);
                Console.WriteLine($"{x,8:F1}{full,14:F2}{discounted,14:F2}");
            }
        }

        // Таблиця з двома входами: рядки — групи, стовпці — місяці
        static void ShowIncomeTable()
        {
            int rows = ReadPositive("Кількість груп (рядків): ");
            if (rows < 0) return;
            int cols = ReadPositive("Кількість місяців (стовпців): ");
            if (cols < 0) return;

            double[] colTotals = new double[cols + 1];

            Console.WriteLine();
            Console.Write($"{"",8}");
            for (int c = 1; c <= cols; c++)
            {
                Console.Write($"{"М" + c,12}");
            }
            Console.WriteLine($"{"Разом",14}");

            for (int r = 1; r <= rows; r++)
            {
                double rowTotal = 0;
                Console.Write($"{"Гр." + r,8}");
                for (int c = 1; c <= cols; c++)
                {
                    double value = (7 + r) * 350 * (1 + 0.05 * c);
                    rowTotal += value;
                    colTotals[c - 1] += value;
                    Console.Write($"{value,12:F2}");
                }
                colTotals[cols] += rowTotal;
                Console.WriteLine($"{rowTotal,14:F2}");
            }

            Console.Write($"{"Разом",8}");
            for (int c = 0; c <= cols; c++)
            {
                Console.Write(c == cols ? $"{colTotals[c],14:F2}" : $"{colTotals[c],12:F2}");
            }
            Console.WriteLine();
        }

        // Повертає додатне ціле або -1 при помилці
        static int ReadPositive(string prompt)
        {
            Console.Write(prompt);
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
            {
                Console.WriteLine("Помилка: потрібне ціле число більше за нуль.");
                return -1;
            }
            return n;
        }
    }
}