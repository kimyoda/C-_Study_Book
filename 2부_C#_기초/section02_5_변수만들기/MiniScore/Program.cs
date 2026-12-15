using System;

namespace MiniScore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 변수 */
            // int thirdShot = 20;
            // Console.WriteLine($"정정 전 셋째 샷 {thirdShot}점");

            /* 리터럴 사용 */
            // thirdShot = 25;
            // Console.WriteLine($"정정 후 셋째 샷 {thirdShot}점");
            // int initialScore = 12;
            // int runningTotal = initialScore + 18;
            // string mode = "연습";

            /* 변수를 만들어 값 저장 후 사용 */
            // Console.WriteLine($"{mode} 합계 {runningTotal}점");
            // Console.WriteLine(1_000);
            // int totalScore; // 선언
            // totalScore = 30; // 첫 대입
            // Console.WriteLine(totalScore);

            // int previousTotal = totalScore; // 이 시점의 정수 값을 복사
            // totalScore = 50;

            // Console.WriteLine($"이전 {previousTotal}점 / 지금 {totalScore}점");

            /* 변수 선언과 동시에 초기화 */
            // int firstShot = 12;
            // int secondShot = 18;
            // int subtotal = firstShot + secondShot;

            // secondShot = 20;
            // Console.WriteLine(subtotal);

            // subtotal = firstShot + secondShot;
            // Console.WriteLine(subtotal);

            /* 형식이 같은 변수 여러 개를 한 번에 선언*/
            // int normalScore = 30, practiceScore = 50;
            // Console.WriteLine($"{normalScore} / {practiceScore}");
            
            /* 상수 */
            // const int ShotsPerPlay = 3;
            // int shotsRecorded = 2;
            // int remaining = ShotsPerPlay - shotsRecorded;

            // Console.WriteLine($"남은 샷 {remaining}회");
            /* 실습 */
            const int ShotsPerPlay = 3;
            int firstShot = 12;
            int secondShot = 18;
            int thirdShot = 20;

            int beforeCorrection = firstShot + secondShot + thirdShot;
            thirdShot = 25;
            int afterCorrection = firstShot + secondShot + thirdShot;

            Console.WriteLine($"샷 {ShotsPerPlay}회");
            Console.WriteLine($"셋째 샷 정정 {thirdShot}점");
            Console.WriteLine($"합계 {beforeCorrection} -> {afterCorrection}점");
        }
    }
}
