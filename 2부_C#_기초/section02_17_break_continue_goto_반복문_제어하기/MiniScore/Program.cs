using System;
using System.Globalization;

namespace MiniScore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* break 문 */
            // int total = 0;
            // for (int value = 1; value <= 10; value++)
            // {
            //     total += value;
            //     if (total >= 22)
            //     {
            //         Console.WriteLine($"멈춘 값: {value}");
            //         break;
            //     }
            // }
            // Console.WriteLine($"누적: {total}");

            /* continue 문 */
            // int sum = 0;
            // for (int value = 1; value <= 10; value++)
            // {
            //     if (value % 3 == 0)
            //     {
            //         continue;
            //     }
            //     sum += value;
            // }
            // Console.WriteLine(sum);

            /* goto */
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3;  col++)
                {
                    if (row == 1 && col == 1)
                    {
                        goto Done;
                    }
                    Console.WriteLine($"{row}, {col}");
                }
            }

            Done:
            Console.WriteLine("탐색 끝");
        }
    }
}
