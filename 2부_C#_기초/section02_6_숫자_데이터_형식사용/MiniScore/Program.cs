using System;

namespace MiniScore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 정수 데이터 */
            // Console.WriteLine(byte.MinValue);
            // Console.WriteLine(byte.MaxValue);
            // Console.WriteLine(int.MaxValue);
            // Console.WriteLine(long.MaxValue);

            /* 부호 있는 정수 데이터 */
            // int latestCount = int.MaxValue;
            // Console.WriteLine(unchecked(latestCount + 1));

            // try
            // {
            //     Console.WriteLine(checked(latestCount + 1));
            // }
            // catch (OverflowException)
            // {
            //     Console.WriteLine("정수 범위 초과");
            // }
            /* 저장 변수 넓히는 */
            // int seconds = 3_000_000;
            // long convertedAfter = unchecked(seconds * 1_000);
            // long widenedBefore = (long)seconds * 1_000;

            // Console.WriteLine(convertedAfter);
            // Console.WriteLine(widenedBefore);

            /* 부호 없는 정수 데이터 형식 */
            // byte rawA = 200;
            // byte rawB = 100;
            // int sum = rawA + rawB;

            // uint attempts = 0;
            // Console.WriteLine(sum);
            // Console.WriteLine(unchecked(attempts - 1u));

            /* 실수 데이터 형식 */
            // double approximate = 0.1 + 0.2;
            // decimal decimalSum = 0.1m + 0.2m;

            // Console.WriteLine(approximate == 0.3);
            // Console.WriteLine(decimalSum == 0.3m);

            /* 숫자 형식 리터럴 값에 접미사 */
            // Console.WriteLine(50 / 3);
            // Console.WriteLine(FormattableString.Invariant($"{50 / 3.0:F2}"));
            // Console.WriteLine(FormattableString.Invariant($"{50m / 3m:F2}"));

            /* 실습 */
            int totalScore = 12 + 18 + 20;
            int shotCount = 3;
            double averageScore = (double)totalScore / shotCount;

            decimal unitFree = 12.50m;
            decimal totalFree = unitFree * shotCount;

            Console.WriteLine($"합계 {totalScore}점");
            Console.WriteLine(FormattableString.Invariant($"평균 {averageScore:F2}점"));
            Console.WriteLine(FormattableString.Invariant($"이용료 {totalFree:F2}"));
        }
    }
}
