using System;

static class Extensions
{
    public static bool IsPrime(this int number)
    {
        if (number < 2)
            return false;

        for (int i = 2; i <= Math.Sqrt(number); i++)
        {
            if (number % i == 0)
                return false;
        }

        return true;
    }

    public static int CountVowels(this string text)
    {
        string vowels = "aeiouyAEIOUYаеєиіїоуюяАЕЄИІЇОУЮЯ";
        int count = 0;

        foreach (char c in text)
        {
            if (vowels.Contains(c))
                count++;
        }

        return count;
    }
}

class Program
{
    static T Max<T>(T a, T b, T c) where T : IComparable<T>
    {
        T max = a;

        if (b.CompareTo(max) > 0)
            max = b;

        if (c.CompareTo(max) > 0)
            max = c;

        return max;
    }

    static T SumArray<T>(T[] array)
    {
        dynamic sum = default(T);

        foreach (T item in array)
        {
            sum += item;
        }

        return sum;
    }

    static void Main()
    {
        try
        {
            Console.WriteLine("Пошук максимального значення");

            Console.WriteLine("int: " + Max(10, 25, 15));
            Console.WriteLine("double: " + Max(3.5, 7.2, 5.1));
            Console.WriteLine("string: " + Max("Apple", "Orange", "Banana"));

            Console.WriteLine();

            Console.WriteLine("Пошук суми елементів масиву");

            int[] intArray = { 1, 2, 3, 4, 5 };
            double[] doubleArray = { 1.5, 2.5, 3.5 };
            decimal[] decimalArray = { 10.2m, 5.8m, 4.0m };

            Console.WriteLine("Сума int масиву: " + SumArray(intArray));
            Console.WriteLine("Сума double масиву: " + SumArray(doubleArray));
            Console.WriteLine("Сума decimal масиву: " + SumArray(decimalArray));

            Console.WriteLine();

            Console.WriteLine("Перевірка простого числа");

            int a = 7;
            int b = 10;

            Console.WriteLine(a + " просте число: " + a.IsPrime());
            Console.WriteLine(b + " просте число: " + b.IsPrime());

            Console.WriteLine();

            Console.WriteLine("Підрахунок голосних у рядку");

            string text = "Hello Ukraine";

            Console.WriteLine("Рядок: " + text);
            Console.WriteLine("Кількість голосних: " + text.CountVowels());
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка: " + ex.Message);
        }
    }
}