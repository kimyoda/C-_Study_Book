using System;
using System.Globalization;

namespace MiniScore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 연산자 */
            // int score = 42;
            // int bonus = 5;

            // int total = score + bonus;
            // bool passed = total >= 45;

            // Console.WriteLine($"{total}: {passed}");

            /* 단항 연산자 */
            // int adjustment = -7;

            // Console.WriteLine(+adjustment);
            // Console.WriteLine(-adjustment);
            // Console.WriteLine(20 - adjustment);

            /* 변환 연산자 */
            // int distance = 17;
            // int attempts = 4;
            // decimal convertedAfter = (decimal)(distance / attempts);
            // decimal convertedBefore = (decimal)distance / attempts;

            // Console.WriteLine((int)-3.9);
            // Console.WriteLine(convertedAfter.ToString("F2", CultureInfo.InvariantCulture));
            // Console.WriteLine(convertedBefore.ToString("F2", CultureInfo.InvariantCulture));

            /* 산술 연산자 */
            // int records = 53;
            // int batchSize = 10;
            // int fullBatches = records / batchSize;
            // int remaining = records % batchSize;
            // int totalBatches = fullBatches + (remaining > 0 ? 1 : 0);

            // Console.WriteLine($"완전한 배치: {fullBatches}");
            // Console.WriteLine($"나머지 레코드: {remaining}");
            // Console.WriteLine($"총 배치: {totalBatches}");
            // Console.WriteLine(-17 % 4);

            /* 문자열 연결 연산자 */
            int baseScore = 10;
            int bonus = 5;
            Console.WriteLine("점수: " + baseScore + bonus);
            Console.WriteLine("점수: " + (baseScore + bonus));
            Console.WriteLine($"점수: {baseScore + bonus}");
        }
    }
}
