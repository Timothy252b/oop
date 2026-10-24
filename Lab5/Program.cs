using System;

class Program
{
    static Random rnd = new Random();

    static int ReadInt(string message)
    {
        int value;
        while (true)
        {
            Console.Write(message);
            try
            {
                value = Convert.ToInt32(Console.ReadLine());
                return value;
            }
            catch
            {
                Console.WriteLine("Ошибка: введите целое число.");
            }
        }
    }

    static int ReadPositiveInt(string message)
    {
        int value;
        while (true)
        {
            value = ReadInt(message);
            if (value > 0) return value;
            Console.WriteLine("Ошибка: число должно быть больше нуля.");
        }
    }

    static int ReadChoice(string message, int min, int max)
    {
        int value;
        while (true)
        {
            value = ReadInt(message);
            if (value >= min && value <= max) return value;
            Console.WriteLine("Ошибка: выберите пункт от " + min + " до " + max + ".");
        }
    }

    static void PrintMatrix(int[,] matrix)
    {
        Console.WriteLine("Матрица:");
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
                Console.Write(matrix[i, j] + " ");
            Console.WriteLine();
        }
    }

    static int[,] CreateMatrix()
    {
        int rows = ReadPositiveInt("Введите количество строк: ");
        int cols = ReadPositiveInt("Введите количество столбцов: ");
        int[,] matrix = new int[rows, cols];

        Console.WriteLine("1 - вручную, 2 - случайно");
        int mode = ReadChoice("Выбор: ", 1, 2);

        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
            {
                if (mode == 1)
                    matrix[i, j] = ReadInt("Элемент [" + i + "," + j + "]: ");
                else
                    matrix[i, j] = rnd.Next(0, 10);
            }

        return matrix;
    }

    static int[,] AddRowsAfterEven(int[,] matrix)
    {
    int rows = matrix.GetLength(0);
    int cols = matrix.GetLength(1);
    int countEven = 0;
    for (int i = 0; i < rows; i++)
        if (i % 2 == 1) countEven++;

    int newRows = rows + countEven;
    int[,] result = new int[newRows, cols];
    int r = 0;

    Console.WriteLine("1 - новые строки вручную, 2 - случайно");
    int mode = ReadChoice("Выбор: ", 1, 2);

    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < cols; j++)
            result[r, j] = matrix[i, j];
        r++;

        if (i % 2 == 1)
        {
            Console.WriteLine("Новая строка после строки с номером " + (i + 1) + ":");
            for (int j = 0; j < cols; j++)
            {
                if (mode == 1)
                    result[r, j] = ReadInt("Элемент [" + r + "," + j + "]: ");
                else
                    result[r, j] = rnd.Next(0, 10);
            }
            r++;
        }
    }

    return result;
    }

    static void PrintJagged(int[][] jagged)
    {
        Console.WriteLine("Рваный массив:");
        for (int i = 0; i < jagged.Length; i++)
        {
            for (int j = 0; j < jagged[i].Length; j++)
                Console.Write(jagged[i][j] + " ");
            Console.WriteLine();
        }
    }

    static int[][] CreateJagged()
    {
        int rows = ReadPositiveInt("Введите количество строк: ");
        int[][] jagged = new int[rows][];

        Console.WriteLine("1 - вручную, 2 - случайно");
        int mode = ReadChoice("Выбор: ", 1, 2);

        for (int i = 0; i < rows; i++)
        {
            int cols = ReadPositiveInt("Количество элементов в строке " + i + ": ");
            jagged[i] = new int[cols];
            for (int j = 0; j < cols; j++)
            {
                if (mode == 1)
                    jagged[i][j] = ReadInt("Элемент [" + i + "][" + j + "]: ");
                else
                    jagged[i][j] = rnd.Next(0, 10);
            }
        }

        return jagged;
    }

    static int[][] AddRowToEnd(int[][] jagged)
    {
        int cols = ReadPositiveInt("Введите количество элементов новой строки: ");
        int[][] result = new int[jagged.Length + 1][];

        for (int i = 0; i < jagged.Length; i++)
            result[i] = jagged[i];

        result[jagged.Length] = new int[cols];
        Console.WriteLine("Заполните новую строку:");
        for (int j = 0; j < cols; j++)
            result[jagged.Length][j] = ReadInt("Элемент [" + jagged.Length + "][" + j + "]: ");

        return result;
    }

    static bool IsLatinLetter(char c)
    {
        return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
    }

    static bool IsDigit(char c)
    {
        return c >= '0' && c <= '9';
    }

    static bool IsIdentifierChar(char c)
    {
        return IsLatinLetter(c) || IsDigit(c) || c == '_';
    }

    static bool IsIdentifier(string word)
    {
        if (word.Length == 0) return false;
        if (!(IsLatinLetter(word[0]) || word[0] == '_')) return false;
        for (int i = 1; i < word.Length; i++)
            if (!IsIdentifierChar(word[i])) return false;
        return true;
    }

    static void PrintShortestIdentifiers(string text)
    {
        char[] separators = { ' ', ',', '.', '!', '?', ':', ';', '\t' };
        string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

        int minLen = int.MaxValue;
        for (int i = 0; i < words.Length; i++)
        {
            if (IsIdentifier(words[i]) && words[i].Length < minLen)
                minLen = words[i].Length;
        }

        if (minLen == int.MaxValue)
        {
            Console.WriteLine("Идентификаторы не найдены.");
            return;
        }

        Console.Write("Самый короткий идентификатор: ");
        for (int i = 0; i < words.Length; i++)
        {
            if (IsIdentifier(words[i]) && words[i].Length == minLen)
                Console.Write(words[i] + " ");
        }
        Console.WriteLine();
    }

    static string ReadString()
    {
        Console.WriteLine("1 - ввести с клавиатуры, 2 - тестовая строка");
        int mode = ReadChoice("Выбор: ", 1, 2);
        if (mode == 2)
            return "static void PrintUpper string info12346: WriteLine ToUpper info, 1234info.";
        Console.Write("Введите строку: ");
        return Console.ReadLine();
    }

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("1. Двумерный массив");
            Console.WriteLine("2. Рваный массив");
            Console.WriteLine("3. Строка");
            Console.WriteLine("4. Выход");
            int choice = ReadChoice("Выбор: ", 1, 4);

            if (choice == 4) break;

            if (choice == 1)
            {
                int[,] matrix = CreateMatrix();
                PrintMatrix(matrix);
                matrix = AddRowsAfterEven(matrix);
                PrintMatrix(matrix);
            }
            else if (choice == 2)
            {
                int[][] jagged = CreateJagged();
                PrintJagged(jagged);
                jagged = AddRowToEnd(jagged);
                PrintJagged(jagged);
            }
            else if (choice == 3)
            {
                string text = ReadString();
                Console.WriteLine("Строка: " + text);
                PrintShortestIdentifiers(text);
            }
        }
    }
}