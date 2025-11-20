
Console.WriteLine("Введите положительное четырёхзначное число: ");
Num num = new Num(int.Parse(Console.ReadLine()!));
num.Parity();

Console.WriteLine();
Console.WriteLine("Введите 2 числа: ");
int a = int.Parse(Console.ReadLine()!);
int b = int.Parse(Console.ReadLine()!);
Duo duo = new Duo(a, b);
duo.Sign();
public class Num
{
    private int numberr;
    public Num(int number)
    {
        while (number < 1000 || number > 9999)
        {
            Console.WriteLine("введите положительное четырёхзначное число:");
            number = int.Parse(Console.ReadLine()!);
        }
        numberr = number;
    }
    public void Parity()
    {
        if (numberr % 2 == 0) Console.WriteLine("число четное");
        else Console.WriteLine("число нечетное");
    }
}

public class Duo
{
    private int a;
    private int b;
    public Duo(int _a, int _b)
    {
        a = _a; b = _b;
    }
    public void Sign()
    {
        if (a == 0 || b == 0) Console.WriteLine("Некорректно");
        else if (a > 0 && b > 0 || a < 0 && b < 0) Console.WriteLine("Один и тот же знак");
        else Console.WriteLine("Разные знаки");
    }
}
