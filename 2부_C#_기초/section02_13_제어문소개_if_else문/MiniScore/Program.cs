using System;
using System.Globalization;

namespace MiniScore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 제어문 */
            // int[] shots = [12, 18, 20];
            // int total = 0;
            // foreach (int shot in shots)
            // {
            //     total += shot;
            // }

            // if (total >= 50)
            // {
            //     Console.WriteLine("목표 달성");
            // }

            // Console.WriteLine($"합계: {total}");

            /* 순차문 */
            // int score = 30;
            // Console.WriteLine($"기본: {score}");
            // score += 15;
            // int withStageBonus = score;
            // score += 5;
            // Console.WriteLine($"스테이지 반영: {withStageBonus}");
            // Console.WriteLine($"최종: {score}"); 

            /* 조건문: if문과 가져가기 */
            // int score = 59;
            // bool alreadyRewarded = false;

            // if (score >= 60 && !alreadyRewarded)
            // {
            //     Console.WriteLine("보상 요청");
            // }
            // Console.WriteLine("처리 종료");

            /* else if 문 */
            // int score = 92;
            // string grade;

            // if (score >= 90)
            // {
            //     grade = "A";
            // }
            // else if (score >= 80)
            // {
            //     grade = "B";
            // }
            // else
            // {
            //     grade = "C";
            // }

            // Console.WriteLine(grade);

            /* 조건문을 사용한 조건 처리 */
            foreach (string raw in new[] {"abc", "101", "90", "60", "59"})
            {
                if (!int.TryParse(raw, out int score))
                {
                    Console.WriteLine($"{raw}: 정수 형식 오류");
                }
                else if (score is < 0 or > 100)
                {
                    Console.WriteLine($"{raw}: 점수 범위 오류");
                }
                else if (score >= 90)
                {
                    Console.WriteLine($"{raw}: 우수");
                }
                else if (score >= 60)
                {
                    Console.WriteLine($"{raw}: 통과");
                }
                else
                {
                    Console.WriteLine($"{raw}: 재도전");
                }
            }
        }
    }
}
