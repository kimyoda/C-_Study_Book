using System;

namespace MiniScore
{
    internal class Program
    {
        static void Main(string[] args)
        {
        //     // 연습 모드에서도 일반 모드와 같은 제목을 사용한다
        //     Console.WriteLine("미니게임 결과");

        //     /*
        //     * 화면을 볼 때 플레이 모드도 구분할 수 있또록
        //     * 제목 다음 줄에 모드 이름을 표시한다.
        //     */
        //     Console.WriteLine("연습 모드");
        //     Console.WriteLine("https://example.com/mini");
        // Console.WriteLine("모드: {0}, 합계: {1}점", "연습", 50);
        // Console.WriteLine("{1}점 / {0} / 다시 {1}점", "연습", 50);
        // Console.WriteLine("[{0, 5}] / {1:D3}", 50, 7);
        // Console.WriteLine("[{0, -5}] / {1:D3}", 50, 7);
        // Console.WriteLine("샷 {0:D2} / 합계 {1}점", 1, 50);
        // Console.WriteLine($"샷 {1:D2} / 합계 {50}점");
        // 결과를 확인하는 사람이 플레이 모드를 바로 식별할 수 있게 맨 위에 표시
        Console.WriteLine("미니게임 결과");
        Console.WriteLine("모드: \"연습\"");
        Console.WriteLine("샷 점수: {0} / {1} / {2}", 12, 18, 20);
        Console.WriteLine("합계: {0}점", 12 + 18 + 20);
        }
    }
}
