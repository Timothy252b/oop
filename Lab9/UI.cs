using System;


public class UI
{
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? s = Console.ReadLine();
            if (int.TryParse(s, out int v)) return v;
            Console.WriteLine("Ошибка: введите целое число.");
        }
    }

    public static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? s = Console.ReadLine();
            if (double.TryParse(s, out double v)) return v;
            Console.WriteLine("Ошибка: введите число.");
        }
    }

    public static void PrintDiapason(Diapason d) => Console.WriteLine(d.ToString());
    public static void PrintDiapasonArray(DiapasonArray a) => a.Print();
    public static void PrintMessage(string msg) => Console.WriteLine(msg);
}
