
using System;
class Program
{
    static void Main()
    {
        /*Console.Write("Skolko uchenikov: ");
        int n = int.Parse(Console.ReadLine());*/

        int h5 = 0, h4 = 0, h3 = 0;

        for (int i = 1; i <= 20; i++)
        {
            //Console.Write($"igra {i}: ");
            int a = int.Parse(Console.ReadLine());

            int s = a / 10;
            int x = a % 10;

            if (s > x)
                h5++;
            else if (s < x)
                h3++;
            else
                h4++;

        }
        Console.WriteLine($"Pobed: {h5}, Proigrishei: {h3}, Nichih: {h4}");


    }
}