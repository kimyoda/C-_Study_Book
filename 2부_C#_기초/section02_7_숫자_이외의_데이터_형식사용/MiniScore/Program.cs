using System;
using System.Globalization;
using System.Text;

namespace MiniScore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 문자 데이터 형식 */
            // char modeCode = 'P';
            // char grade = 'A';

            // Console.WriteLine($"모드 코드 {modeCode}, 등급 {grade}");
            // Console.WriteLine(char.IsLetter(modeCode));

            /* 문자열 데이터 형식 */
            // string rawName = "   유나   ";
            // string displayName = rawName.Trim();

            // Console.WriteLine($"[{rawName}]");
            // Console.WriteLine($"[{displayName}]");
            // Console.WriteLine(displayName.Length);

            /* 비교 기준 */
            // string inputMode = "  practice  ";
            // string mode = inputMode.Trim();

            // Console.WriteLine(mode == "PRACTICE");
            // Console.WriteLine(string.Equals(mode, "PRACTICE", StringComparison.OrdinalIgnoreCase));

            // string name = "유나😀";
            // Console.WriteLine(name.Length);
            // Console.WriteLine(new StringInfo(name).LengthInTextElements);
            // Console.WriteLine(Encoding.UTF8.GetByteCount(name));

            /* 논리 데이터 형시 */
            // bool isSubmitted = true;
            // bool isPractice = false;

            // Console.WriteLine($"제출 여부 {isSubmitted}");
            // Console.WriteLine($"연습 모드 {isPractice}");
            // Console.WriteLine($"일반 모드 {!isPractice}");
            
            /* 상수 */
            // const char PracticeCode = 'P';
            // const string PracticeLabel = "연습";

            // char currentMode = 'P';
            // Console.WriteLine($"{PracticeCode} / {PracticeLabel}");
            // Console.WriteLine(currentMode == PracticeCode);

            /* 닷넷 데이터 형식 */
            // System.Int32 total = 50;
            // int score = total;
            // Console.WriteLine(score);
            // Console.WriteLine(typeof(int) == typeof(System.Int32));

            // Guid playId = Guid.Parse("3a0e73df-aa2a-420a-b2d2-cf66b93562a4");
            // Console.WriteLine(playId.ToString("D"));

            /* 래퍼 형식 */
            // int score = 50;
            // object boxed = score;
            // score = 55;

            // int restored = (int)boxed;
            // long widened = restored;

            // Console.WriteLine(boxed.GetType().Name);
            // Console.WriteLine(restored);
            // Console.WriteLine(widened);
            // Console.WriteLine(score);

            /* 적용 */
            const char PracticeCode = 'P';
            string rawName = "  유나  ";
            string displayName = rawName.Trim();
            bool isSubmitted = true;
            int totalScore = 12 + 18 + 20;

            Console.WriteLine($"[{PracticeCode}] {displayName}");
            Console.WriteLine($"합계 {totalScore}점 / 제출 여부 {isSubmitted}");
        }
    }
}
