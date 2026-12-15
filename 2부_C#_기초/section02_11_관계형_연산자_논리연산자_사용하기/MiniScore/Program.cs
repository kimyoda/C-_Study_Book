using System;
using System.Globalization;

namespace MiniScore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 관계형 연산자 */
        //    int score = 40;
        //    string status = "READY";

        //    Console.WriteLine(score > 40);
        //    Console.WriteLine(score >= 40);
        //    Console.WriteLine(score != 0);
        //    Console.WriteLine(status == "ready");
        //    Console.WriteLine(string.Equals(status, "ready", StringComparison.OrdinalIgnoreCase));

        /* 논리 연산자*/
        bool cached = true;

        Console.WriteLine(cached || LoadRecord());
        Console.WriteLine(false && LoadRecord());
        Console.WriteLine(cached | LoadRecord());
        Console.WriteLine(true ^ true);

        static bool LoadRecord()
        {
            Console.WriteLine("조회 수행");
            return false;        
        }
        }
    }
}
