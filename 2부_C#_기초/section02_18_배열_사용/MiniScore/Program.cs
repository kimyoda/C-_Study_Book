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
            int[] scores = new int[3];
            string?[] labels = new string?[2];
            scores[1] = 42;
            labels[0] = "제출";

            Console.WriteLine(string.Join(", ", scores));
            Console.WriteLine(labels[1] is null);
        }
    }
}
