using System;


public class Diapason
{
    private double x;
    private double y;
    private static int objectsCount = 0;

    public Diapason()
    {
        this.x = 0;
        this.y = 0;
        objectsCount++;
    }

    public Diapason(double x, double y)
    {
        if (x > y) throw new ArgumentException("x не может быть больше y");
        this.x = x;
        this.y = y;
        objectsCount++;
    }

    public double X
    {
        get { return x; }
        set
        {
            if (value > y) throw new ArgumentException("x не может быть больше y");
            x = value;
        }
    }

    public double Y
    {
        get { return y; }
        set
        {
            if (value < x) throw new ArgumentException("y не может быть меньше x");
            y = value;
        }
    }

    public static int ObjectsCount
    {
        get { return objectsCount; }
    }

    public void Print()
    {
        Console.WriteLine($"[{x}; {y}]");
    }

    public bool Contains(double value)
    {
        return value >= x && value <= y;
    }

    public static bool ContainsStatic(Diapason d, double value)
    {
        return value >= d.x && value <= d.y;
    }

    public static Diapason operator !(Diapason d)
    {
        return new Diapason(d.x, d.y);
    }

    public static double Length(Diapason d)
    {
        return Math.Abs(d.y - d.x);
    }

    public static Diapason operator ++(Diapason d)
    {
        d.x += 1;
        d.y += 1;
        return d;
    }

    public static explicit operator int(Diapason d)
    {
        return (int)d.x;
    }

    public static implicit operator double(Diapason d)
    {
        return d.y;
    }

    public static Diapason operator +(Diapason d, int value)
    {
        return new Diapason(d.x + value, d.y + value);
    }

    public static Diapason operator +(int value, Diapason d)
    {
        return new Diapason(d.x + value, d.y + value);
    }

    public static bool operator <(Diapason d, int value)
    {
        return d.Contains(value);
    }

    public static bool operator >(Diapason d, int value)
    {
        return !d.Contains(value);
    }

    public static bool operator ==(Diapason d1, Diapason d2)
    {
        return d1.x == d2.x && d1.y == d2.y;
    }

    public static bool operator !=(Diapason d1, Diapason d2)
    {
        return !(d1 == d2);
    }
    public override string ToString()
    {
        return $"[{x}; {y}]";
    }
    public override bool Equals(object? obj)
    {
        if (!(obj is Diapason)) return false;
        return this == (Diapason)obj;
    }
    public override int GetHashCode()
    {
        return x.GetHashCode() ^ y.GetHashCode();
    }
}
