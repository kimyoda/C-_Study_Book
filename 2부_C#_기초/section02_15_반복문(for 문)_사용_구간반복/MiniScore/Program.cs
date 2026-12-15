using System;
using System.Globalization;

namespace MiniScore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* for 문으로 반복 */
            // int evenSum = 0;
            // for (int n = 2; n <= 10; n += 2)
            // {
            //     evenSum += n;
            // }
            // Console.WriteLine($"짝수 합: {evenSum}");

            // for (int n = 3; n >= 1; n--)
            // {
            //     Console.WriteLine(new string('*', n));
            // }

            /* 무한 루프 */
            // int attempts = 0;
            // for (;;)
            // {
            //     attempts++;
            //     Console.WriteLine($"시도 {attempts}");
            //     if (attempts >= 3)
            //     {
            //         break;
            //     }
            // }

            /* for 문으로 1부터 4까지 팩토리얼 값 출력 */
            // long factorial = 1;
            // for (int value = 1; value <= 4; value++)
            // {
            //     factorial = checked(factorial * value);
            //     Console.WriteLine($"{value}! = {factorial}");
            // }

            /* 구구단 가로 출력*/
            for (int multiplier = 1; multiplier <= 9; multiplier++)
            {
                for (int dan = 2; dan <= 9; dan++)
                {
                    Console.Write($"{dan}x{multiplier}={dan * multiplier, 2} ");
                }
                Console.WriteLine();
            }
        }
    }
}
