using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите N (N >= 3): ");
        int N = int.Parse(Console.ReadLine());

        if (N < 3)
        {
            Console.WriteLine("Ошибка: N должно быть >= 3");
            return;
        }

        double a1 = 1;
        double a2 = 2;

        Console.WriteLine("Последовательность:");
        Console.Write(a1 + " " + a2 + " ");

        double sumOdd = 0;
        double productEven = 1;

        if (a1 % 1 == 0) 
        {
            if ((int)a1 % 2 != 0)
                sumOdd += a1;
        }

        if (a2 % 1 == 0)
        {
            if ((int)a2 % 2 == 0)
                productEven *= a2;
        }

        double prev2 = a1;
        double prev1 = a2;

        for (int i = 3; i <= N; i++)
        {
            double current = (prev1 + prev2) / 2;

            Console.Write(current + " ");

            if (current % 1 == 0)
            {
                if ((int)current % 2 == 0)
                    productEven *= current;
                else
                    sumOdd += current;
            }

            prev2 = prev1;
            prev1 = current;
        }

        Console.WriteLine();
        Console.WriteLine("Сумма нечетных членов: " + sumOdd);
        Console.WriteLine("Произведение четных членов: " + productEven);
    }
}