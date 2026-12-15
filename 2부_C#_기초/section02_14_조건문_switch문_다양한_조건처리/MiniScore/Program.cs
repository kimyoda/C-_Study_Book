using System;
using System.Globalization;

namespace MiniScore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* switch 문 */
            // string state = "done";

            // switch (state)
            // {
            //     case "queued":
            //     case "retry":
            //         Console.WriteLine("대기열");
            //         break;
            //     case "running":
            //         Console.WriteLine("처리 중");
            //         break;
            //     default:
            //         Console.Write("알 수 없는 상태");
            //         break;
            // }

            /* switch 문 사용 */
            // string command = " STATUS ";
            // switch (command.Trim().ToLowerInvariant())
            // {
            //     case "start":
            //         Console.WriteLine("작업 시작");
            //         break;
            //     case "status":
            //         Console.WriteLine("작업 조회");
            //         break;
            //     default: 
            //         Console.WriteLine("지원하지 않는 명령");
            //         break;
            // }

            /* switch 값 계산 */
            int statusCode = 404;

            string category = statusCode switch
            {
                >= 200 and < 300 => "성공",
                429 => "요청 제한",
                >= 400 and < 500 => "요청 오류",
                >= 500 and < 600 => "서버 오류",
                _ => "기타",
            };
            Console.WriteLine(category);
        }
    }
}
