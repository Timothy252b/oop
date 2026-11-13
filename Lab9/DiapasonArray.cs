using System;


public class DiapasonArray
{
    private Diapason[] arr;

    public DiapasonArray()
    {
        arr = new Diapason[0];
    }

    public DiapasonArray(int size)
    {
        if (size < 0) throw new ArgumentException("Размер не может быть отрицательным");
        arr = new Diapason[size];
        Random rnd = new Random();
        for (int i = 0; i < size; i++)
        {
            double a = rnd.Next(-100, 100);
            double b = rnd.Next(-100, 100);
            arr[i] = new Diapason(Math.Min(a, b), Math.Max(a, b));
        }
    }

    public DiapasonArray(int size, bool fromKeyboard)
    {
        if (size < 0) throw new ArgumentException("Размер не может быть отрицательным");
        arr = new Diapason[size];
        if (fromKeyboard)
        {
            for (int i = 0; i < size; i++)
            {
                Console.WriteLine($"Элемент {i + 1}:");
                Console.Write("  x: ");
                double a = double.Parse(Console.ReadLine()!);
                Console.Write("  y: ");
                double b = double.Parse(Console.ReadLine()!);
                arr[i] = new Diapason(Math.Min(a, b), Math.Max(a, b));
            }
        }
    }

    public int Length
    {
        get { return arr.Length; }
    }

    public Diapason this[int index]
    {
        get
        {
            if (index < 0 || index >= arr.Length)
                throw new ArgumentException("Индекс вне диапазона массива");
            return arr[index];
        }
        set
        {
            if (index < 0 || index >= arr.Length)
                throw new ArgumentException("Индекс вне диапазона массива");
            arr[index] = value;
        }
    }

    public void Print()
    {
        for (int i = 0; i < arr.Length; i++)
        {
            Console.WriteLine($"[{i}] {arr[i]}");
        }
    }
}
