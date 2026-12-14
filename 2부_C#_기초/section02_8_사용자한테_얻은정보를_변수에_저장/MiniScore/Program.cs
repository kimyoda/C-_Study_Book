using System;
using System.Globalization;

namespace MiniScore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 문자열 입력 관련 메서드 */
            // Console.WriteLine("참가자 이름을 입력하세요.");
            // string? name = Console.ReadLine();

            // if (name is null)
            // {
            //     Console.WriteLine("입력이 종료됐습니다.");
            // }
            // else
            // {
            //     Console.WriteLine($"받은 값 [{name}]");
            // }

            /* 형식 변환 */
            // int fromText = int.Parse("25");
            // int converted = Convert.ToInt32(12.9);
            // int cast = (int)12.9;

            // Console.WriteLine(fromText);
            // Console.WriteLine(converted);
            // Console.WriteLine(cast);

            /* 숫자의 점수 규칙 확인 */
            // string rawScore = "101";
            // bool parsed = int.TryParse(rawScore, out int score);

            // Console.WriteLine($"변환 성공 {parsed}");
            // Console.WriteLine($"0~100 범위 {parsed && score >= 0 && score <= 100}");

            /* 소수나 한 글자를 읽는 경우 */
            // bool rateParsed = decimal.TryParse("12.5", NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal rate);
            // bool modeParsed = char.TryParse("P", out char mode);

            // Console.WriteLine(FormattableString.Invariant($"{rateParsed} / {rate}"));
            // Console.WriteLine($"{modeParsed} / {mode}");

            /* 이진수 */
            // int flags = 0b0000_0101;
            // string binary = Convert.ToString(flags, 2);

            // Console.WriteLine(flags);
            // Console.WriteLine(binary);
            // Console.WriteLine(binary.PadLeft(8, '0'));
            // Console.WriteLine(Convert.ToInt32("00000101", 2));

            /* var 키워드로 암시적으로 형식화된 로컬 변수 */
            // var score = 25;
            // var scoreText = "25";
            // var unitFee = 12.50m;

            // score = 30;
            // Console.WriteLine($"{score.GetType().Name} / {score}");
            // Console.WriteLine(scoreText.GetType().Name);
            // Console.WriteLine(unitFee.GetType().Name);

            /* 변수 기본값을 default 키워드로 설정 */
            // int zeroScore = default;
            // int? pendingScore = default;
            // string? nickname = default;

            // Console.WriteLine(zeroScore);
            // Console.WriteLine(pendingScore is null);
            // Console.WriteLine(nickname is null);

            /* 튜플 */
            // (int First, int Second) shots = (12, 18);
            // Console.WriteLine(shots.First);
            // Console.WriteLine(shots.Second);

            /* 실습 */
            const int MiniScore = 0;
            const int MaxScore = 100;

            Console.WriteLine("셋째 샷 점수를 입력하세요.");
            string? raw = Console.ReadLine();

            if (raw is null)
            {
                Console.WriteLine("입력이 종료됐습니다.");
                return;
            }

            if (string.IsNullOrWhiteSpace(raw))
            {
                Console.WriteLine("점수가 비어 있습니다.");
                return;
            }

            if (!int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int thirdShot))
            {
                Console.WriteLine("정수로 읽을 수 없습니다.");
                return;
            }

            if (thirdShot < MinScore || thirdShot > MaxScore)
            {
                Console.WriteLine("점수는 0~100 범위여야 합니다.");
                return;
            }

            int totalScore = 12 + 18 + thirdShot;
            Console.WriteLine($"합계 {totalScore}점");
        }
    }
}
