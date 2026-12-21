using System;
using System.Globalization;

namespace MiniScore
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            /* Main 메서드 명령줄 인수 */
            if (args.Length != 2 || !int.TryParse(args[1], out int score))
            {
                Console.WriteLine("사용법: 이름 점수");
                return 2;
            }

            Console.WriteLine($"{args[0]}: {score}점");
            return 0;
            /* 함수 정의 후 사용 */
            // RunLog.Start();
            // RunLog.Finish();
            // int total = CalculateScore(42, 5);
            // PrintScore(total);

            /* 매개변수가 있는 함수  */
            // int original = 42;
            // ShowAdjusted(original, 5);
            // Console.WriteLine($"호출자: {original}");

            /* 반환값이 있는 함수 */
            // Console.WriteLine(CalculateFee(0, 1500));
            // Console.WriteLine(CalculateFee(3, 1500));

            /* 함수를 사용하여 큰 값과 작은 값, 절댓값 구하기 */
            // Console.WriteLine(Larger(42, 17));
            // Console.WriteLine(Smaller(42, 17));
            // Console.WriteLine(Magnitude(-7));
            // Console.WriteLine(Magnitude(int.MinValue));

            /* XML 문서를 사용하여 함수 설명 작성 */
            // Console.WriteLine(PriceRules.CalculateMinorUnits(2, 125025));

            /* 기본 매개변수 */
            // Console.WriteLine(Score(42));
            // Console.WriteLine(Score(42, 5));

            /* 명명된 매개변수 */
            // Console.WriteLine(Remaining(used: 2, total: 5));

            /* 함수 오버로드: 다중 정의 */
            // Console.WriteLine(ScoreText.Format(42));
            // Console.WriteLine(ScoreText.Format("유나", 42));
            
            /* 재귀 함수 */
            // Console.WriteLine(Factorial(4));
            // Console.WriteLine(PowerOfTwo(2));

            /* 전역 변수와 지역 변수 */
            // EventCounter.AddBatch();
            // EventCounter.AddBatch();
            // Console.WriteLine(EventCounter.Total());

            /* 화살표 함수 */
            // Console.WriteLine(AddFive(42));
            // Func<int, int> addFive = value => value + 5;
            // Console.WriteLine(addFive(42));

            /* 식 본문 메서드 */
            // Label.Print(42);
            // Console.WriteLine(Label.FormatWithUnit(42));

            /* 로컬 함수 */
            // int threshold = 40;
            // Console.WriteLine(IsPassing(42));
            // Console.WriteLine(IsPassing(35));
            // Console.WriteLine(ApplyBonus(42, 5));
            // bool IsPassing(int score) => score >= threshold;
        }
        // static int ApplyBonus(int score, int bonus) => score + bonus;
        // static class Label
        // {
        //     public static string FormatWithUnit(int score) => $"{score}점";
        //     public static void Print(int score) => Console.WriteLine(FormatWithUnit(score));
        // }
        // static int AddFive(int value) => value + 5;
        // static class EventCounter
        // {
        //     private static int _total;

        //     public static void AddBatch()
        //     {
        //         int batchSize = 3;
        //         _total += batchSize;
        //     }

        //     public static int Total() => _total;
        // }
        // static long Factorial(int n)
        // {
        //     if (n < 0)
        //     {
        //         throw new ArgumentOutOfRangeException(nameof(n));
        //     }

        //     if (n <= 1)
        //     {
        //         return 1;
        //     }

        //     return checked(n * Factorial(n - 1));
        // }

        // static long PowerOfTwo(int exponet)
        // {
        //     if (exponet < 0)
        //     {
        //         throw new ArgumentOutOfRangeException(nameof(exponet));
        //     }

        //     if (exponet == 0)
        //     {
        //         return 1;
        //     }

        //     return checked(2 * PowerOfTwo(exponet - 1));
        // }

        // static class ScoreText
        // {
        //     public static string Format(int score) => $"{score}점";
        //     public static string Format(string player, int score) => $"{player}: {score}점";
        // }
        // static int Remaining(int total, int used)
        // {
        //     return total - used;
        // }
        // static int Score(int baseScore, int bonus = 0)
        // {
        //     return baseScore + bonus;
        // } 
        // static class PriceRules
        // {
        //     /// <summary>상품의 합계 금액을 최소 화폐 단위로 계산한다.</summary>
        //     /// <param name="quantity">구매 수량입니다.</param>
        //     /// <param name="unitPrice">최소 화폐 단위로 저장한 단가이다.</param>
        //     /// <returns>최소 화폐 단위의 합계입니다.</returns>
        //     public static long CalculateMinorUnits(int quantity, int unitPrice)
        //     {
        //         return checked((long)quantity * unitPrice);
        //     }
        // }
        // static int Larger(int left, int right)
        // {
        //     return left >= right ? left : right;
        // }
        // static int Smaller(int left, int right)
        // {
        //     return left <= right ? left : right;
        // }
        
        // static long Magnitude(int value)
        //     => value < 0 ? -(long)value : value;
        

        // static int CalculateFee(int quantity, int price)
        // {
        //     if (quantity <= 0)
        //     {
        //         return 0;
        //     }

        //     return checked(quantity * price);
        // }
        // static void ShowAdjusted(int score, int bonus)
        // {
        //     score += bonus;
        //     Console.WriteLine($"함수 안: {score}");
        // }

        // static void PrintSectionTitle(string title)
        // {
        //     Console.WriteLine($"[{title}]");
        // }
        // static class RunLog
        // {
        //     public static void Start()
        //     {
        //         Console.WriteLine("시작");
        //     }

        //     public static void Finish()
        //     {
        //         Console.WriteLine("완료");
        //     }
        // }

        /* 매개변수와 반환값 */
        // static int CalculateScore(int score, int bonus)
        // {
        //     return score + bonus;
        // }

        // static void PrintScore(int score)
        // {
        //     Console.WriteLine($"최종 점수: {score}");
        // }
    }
}
