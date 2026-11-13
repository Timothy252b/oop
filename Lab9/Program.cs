using System;

class Program
{
    public static Diapason FindMax(DiapasonArray a)
    {
        if (a.Length == 0) throw new ArgumentException("Массив пуст");
        Diapason max = a[0];
        double maxLen = Diapason.Length(a[0]);
        for (int i = 1; i < a.Length; i++)
        {
            double len = Diapason.Length(a[i]);
            if (len > maxLen)
            {
                maxLen = len;
                max = a[i];
            }
        }
        return max;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("=== Часть 1 ===");
        Diapason d1 = new Diapason(2.5, 10.7);
        Diapason d2 = new Diapason(-3, 4);
        UI.PrintDiapason(d1);
        UI.PrintDiapason(d2);

        double v1 = 6.0;
        Console.WriteLine($"Число {v1} в диапазоне d1 (метод): {d1.Contains(v1)}");
        Console.WriteLine($"Число {v1} в диапазоне d2 (статический): {Diapason.ContainsStatic(d2, v1)}");

        Console.WriteLine($"Создано объектов: {Diapason.ObjectsCount}");

        Console.WriteLine("\n=== Часть 2 ===");
        Diapason d3 = new Diapason(1, 5);
        Console.Write("Исходный d3: ");
        UI.PrintDiapason(d3);

        Diapason d4 = ++d3;
        Console.Write("++d3 (d4): ");
        UI.PrintDiapason(d4);

        Console.WriteLine($"Длина диапазона d4: {Diapason.Length(d4)}");

        Console.WriteLine($"Приведение к int (целая часть x): {(int)d4}");
        double y = d4;
        Console.WriteLine($"Приведение к double (y): {y}");

        Diapason d5 = d4 + 3;
        Console.Write("d4 + 3 (d5): ");
        UI.PrintDiapason(d5);

        Diapason d6 = 10 + d4;
        Console.Write("10 + d4 (d6): ");
        UI.PrintDiapason(d6);

        Diapason d7 = new Diapason(0, 10);
        Console.WriteLine($"d7 < 5 (число в диапазоне): {d7 < 5}");
        Console.WriteLine($"d7 < 15 (число вне диапазона): {d7 < 15}");

        Console.WriteLine("\n=== Часть 3 ===");
        int n = UI.ReadInt("Введите размер массива: ");
        DiapasonArray arr1 = new DiapasonArray(n);
        Console.WriteLine("Массив (случайные значения):");
        UI.PrintDiapasonArray(arr1);

        DiapasonArray arr2 = new DiapasonArray(n, true);
        Console.WriteLine("Массив (введён с клавиатуры):");
        UI.PrintDiapasonArray(arr2);

        DiapasonArray arr3 = new DiapasonArray();
        Console.WriteLine($"Пустой массив, длина = {arr3.Length}");

        Console.WriteLine("Демонстрация индексатора:");
        if (arr1.Length > 0)
        {
            arr1[0] = new Diapason(-50, 50);
            UI.PrintDiapason(arr1[0]);
        }

        try
        {
            UI.PrintDiapason(arr1[999]);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Исключение: {ex.Message}");
        }

        if (arr1.Length > 0)
        {
            Console.Write("Максимальный диапазон (по длине) в arr1: ");
            UI.PrintDiapason(FindMax(arr1));
        }

        Console.WriteLine($"Всего объектов: {Diapason.ObjectsCount}");

        Console.ReadKey();
    }
}