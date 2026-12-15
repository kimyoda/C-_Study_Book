using System;
using System.Globalization;

namespace MiniScore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 할당 연산자 */
            // int oldScore = 42;
            // int newScore = 47;

            // int temporary = oldScore;
            // oldScore = newScore;
            // newScore = temporary;
            // Console.WriteLine($"{oldScore}, {newScore}");

            // (oldScore, newScore) = (newScore, oldScore);
            // Console.WriteLine($"{oldScore}, {newScore}");

            // int stock = 10;
            // stock -= 4;
            // stock += 2;
            // Console.WriteLine(stock);

            /* 증감 연산자 */
            // int[] scores = [10, 20];
            // int index = 0;
            // scores[index++] += 3;
            // Console.WriteLine($"{scores[0]}, {scores[1]} / index={index}");

            int count = 2;
            int prior = count++;
            int next = ++count;

            Console.WriteLine($"후위 결과: {prior}");
            Console.WriteLine($"전위 결과: {next}");
            Console.WriteLine($"저장된 값: {count}");
        }
    }
}
