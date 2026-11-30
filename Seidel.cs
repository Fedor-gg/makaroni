using System;

class Program
{
    static void Main()
    {
        double[,] A1 = { { 10, 1, 2 }, { 2, 10, 1 }, { 1, 2, 10 } };
        double[] b1 = { 18, 25, 35 };

        double[,] A2 = { { 3, 1, 1 }, { 1, 3, 1 }, { 1, 1, 3 } };
        double[] b2 = { 8, 10, 12 };

        double[,] A3 = { { 3, 1 }, { 1, 4 } };
        double[] b3 = { 5, 9 };

        Console.WriteLine("=== Система 1 (рабочая) ===");
        var r1 = Seidel(A1, b1, 1e-6);
        Console.WriteLine($"Ответ: ({r1.x[0]:F6}; {r1.x[1]:F6}; {r1.x[2]:F6}), шагов: {r1.steps}\n");

        Console.WriteLine("=== Система 2 (граничная) ===");
        var r2 = Seidel(A2, b2, 1e-6);
        Console.WriteLine($"Ответ: ({r2.x[0]:F6}; {r2.x[1]:F6}; {r2.x[2]:F6}), шагов: {r2.steps}\n");

        Console.WriteLine("=== Система 3 (2x2) ===");
        var r3 = Seidel(A3, b3, 1e-6);
        Console.WriteLine($"Ответ: ({r3.x[0]:F6}; {r3.x[1]:F6}), шагов: {r3.steps}\n");

        Console.WriteLine("=== Сравнение: базовые итерации vs Зейдель ===");
        Compare("Система 1", A1, b1, 1e-6);
        Compare("Система 2", A2, b2, 1e-6);
        Compare("Система 3", A3, b3, 1e-6);

        Console.WriteLine("\n=== Ловушка: переставленная система (лимит 10) ===");
        double[,] ABad = { { 2, 10, 1 }, { 10, 1, 2 }, { 1, 2, 10 } };
        double[] bBad = { 25, 18, 35 };
        var rb = Seidel(ABad, bBad, 1e-6, 10);
        Console.WriteLine($"Шаги: {rb.steps}, вектор: ({rb.x[0]:E6}; {rb.x[1]:E6}; {rb.x[2]:E6})");
        Console.WriteLine("// Диагональ (2, 1, 10) не доминирует: |2| < 11, |1| < 12.");
        Console.WriteLine("// Метод расходится: свежие значения ускоряют разлёт.\n");

        Console.WriteLine("=== Цена точности (eps = 1e-2, 1e-4, 1e-6) ===");
        foreach (var eps in new[] { 1e-2, 1e-4, 1e-6 })
        {
            var t = Seidel(A1, b1, eps);
            Console.WriteLine($"eps = {eps:E0} -> {t.steps} итераций");
        }
        Console.WriteLine("// Экономия: свежее значение сразу работает в той же итерации,");
        Console.WriteLine("// шаг начинается не с нуля, а с уже улучшенной половиной вектора.");
    }

    static (double[] x, int steps) Seidel(double[,] A, double[] b,
        double eps, int maxSteps = 100)
    {
        int n = b.Length;
        double[] x = new double[n];
        for (int k = 1; k <= maxSteps; k++)
        {
            double d = 0;
            for (int i = 0; i < n; i++)
            {
                double old = x[i];
                double s = 0;
                for (int j = 0; j < n; j++)
                    if (j != i) s += A[i, j] * x[j];
                x[i] = (b[i] - s) / A[i, i];
                d = Math.Max(d, Math.Abs(x[i] - old));
            }
            Console.WriteLine($"{k,2}  {x[0],10:F5} {x[1],10:F5} {x[2],10:F5}  d = {d:E1}");
            if (d < eps) return (x, k);
        }
        return (x, -1);
    }

    static (double[] x, int steps) Basic(double[,] A, double[] b,
        double eps, int maxSteps = 100)
    {
        int n = b.Length;
        double[] x = new double[n];
        for (int k = 1; k <= maxSteps; k++)
        {
            double[] xn = new double[n];
            double d = 0;
            for (int i = 0; i < n; i++)
            {
                double s = 0;
                for (int j = 0; j < n; j++)
                    if (j != i) s += A[i, j] * x[j];
                xn[i] = (b[i] - s) / A[i, i];
                d = Math.Max(d, Math.Abs(xn[i] - x[i]));
            }
            x = xn;
            if (d < eps) return (x, k);
        }
        return (x, -1);
    }

    static void Compare(string name, double[,] A, double[] b, double eps)
    {
        var b1 = Basic(A, b, eps);
        var s1 = Seidel(A, b, eps);
        Console.WriteLine($"{name}: базовые — {b1.steps}, Зейдель — {s1.steps}");
    }
}