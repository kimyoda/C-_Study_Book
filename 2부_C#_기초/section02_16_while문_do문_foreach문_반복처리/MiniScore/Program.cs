using System;
using System.Globalization;

namespace MiniScore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* while 문 */
            // int index = 1;
            // int total = 0;
            // while (index <= 5)
            // {
            //     total += index;
            //     index++;
            // }
            // Console.WriteLine(total);

            // int remaining = 3;
            // while (remaining > 0)
            // {
            //     Console.WriteLine($"남은 작업: {remaining}");
            //     remaining--;
            // }

            /* 피보나치 수열을 while 문으로 표현 */
            // int current = 0;
            // int next = 1;
            // int count = 0;

            // while (count < 7)
            // {
            //     Console.WriteLine(current);
            //     int sum = current + next;
            //     current = next;
            //     next = sum;
            //     count++;
            // }

            /* do while 반복문으로 최소 한번 실행 */
            // int retryLimit = 0;
            // int calls = 0;
            // do
            // {
            //     calls++;
            // } while (calls < retryLimit);
            // Console.WriteLine($"실행 횟수: {calls}");

            // int value = 1;
            // int total = 0;
            // do
            // {
            //     if (value % 3 == 0 && value % 4 == 0)
            //     {
            //         total += value;
            //     }
            //     value++;
            // } while (value <= 100);
            // Console.WriteLine($"공배수 합: {total}");

            int[] points = [12, 18, 20];
            int total = 0;
            foreach (int point in points)
            {
                total += point;
            }
            Console.WriteLine(total);

            foreach (char unit in "A한")
            {
                Console.WriteLine(unit);
            }
        }
    }
}
