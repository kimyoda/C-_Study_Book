using System;
using System.Globalization;

namespace MiniScore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 배열 */
            // int[] fixedShots = [12, 18, 20];
            // var notices = new List<string> { "시작" };
            // notices.Add("완료");

            // var scoreByUser = new Dictionary<int, int> { [1201] = 50 };
            // Console.WriteLine($"{fixedShots.Length}, {notices.Count}, {scoreByUser[1201]}");

            /* 배열 예시 */
            // int[] original = [10, 20, 30];
            // int[] sameArray = original;
            // int[] copied = (int[])original.Clone();

            // sameArray[0] = 99;
            // Console.WriteLine($"{original[0]}, {sameArray[0]}, {copied[0]}");

            /* 배열 선언 */
            // int[] scores = new int[3];
            // string?[] labels = new string?[2];
            // scores[1] = 42;
            // labels[0] = "제출";

            // Console.WriteLine(string.Join(", ", scores));
            // Console.WriteLine(labels[1] is null);

            /* 1차원 배열 */
            // int[] scores = [80, 85, 90];
            // int sum = 0;

            // for (int i = 0; i < scores.Length; i++)
            // {
            //     sum += scores[i];
            //     Console.WriteLine($"{i + 1}번째: {scores[i]}");
            // }

            // if (scores.Length > 0)
            // {
            //     decimal average = (decimal)sum / scores.Length;
            //     Console.WriteLine($"합계 {sum} / 평균 {average.ToString("F1", CultureInfo.InvariantCulture)}");
            // }

            /* 다차원 배열 */
            // int[,] scores =
            // {
            //     { 10, 20, 30},
            //     { 40, 50, 60},
            // };

            // Console.WriteLine($"차원 {scores.Rank} / 원소 {scores.Length}" );
            // for (int row = 0; row < scores.GetLength(0); row++)
            // {
            //     int sum = 0;
            //     for (int col = 0; col < scores.GetLength(1); col++)
            //     {
            //         sum += scores[row, col];
            //     }
            //     Console.WriteLine($"행 {row}: {sum}");
            // }
            // int[,,] cube = new int[2, 2, 3];
            // cube[1, 0, 2] = 47;
            // Console.WriteLine($"{cube.Rank}차원 / {cube.Length}칸 / {cube[1, 0, 2]}");

            /* 가변 배열 */
            // int[][] attempts = [[12, 18], [], [20, 16, 15]];

            // for (int row = 0; row < attempts.Length; row++)
            // {
            //     int[] shots = attempts[row];
            //     int total = 0;
            //     foreach (int shot in shots)
            //     {
            //         total += shot;
            //     }
            //     Console.WriteLine($"플레이 {row}: {shots.Length}타 / {total}점");
            // }

            var scores = new[] { 12, 18, 20};
            var largeCounts = new[] { 1, 10_000_000_000L };
            int[] collected = [3, 6, 9];

            Console.WriteLine(scores.GetType().Name);
            Console.WriteLine(largeCounts.GetType().Name);
            Console.WriteLine(collected.Length);
        }
    }
}
