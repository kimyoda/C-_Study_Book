namespace MiniScore
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /* 제어문, 배열, 메서드 */
            int[] scores = { 42, 17, 35};
            int total = 0;
            foreach (int score in scores)
            {
                if (IsPassing(score))
                {
                    total += score;
                }
            }
            Console.WriteLine($"통과 점수 합계: {total}");
        }
        static bool IsPassing(int score) => score >= 30;
    }
}
