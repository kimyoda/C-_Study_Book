using System;
using System.Globalization;

namespace MiniScore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 비트 연산자 */
            // int current = 0b_0010_1010;
            // int mask = 0b_0000_1000;

            // Console.WriteLine((current & mask).ToString("B8"));
            // Console.WriteLine((current | 0b_0000_1000).ToString("B8"));
            // Console.WriteLine((current ^ mask).ToString("B8"));
            // Console.WriteLine((~current & 0xFF).ToString("B8"));

            /* 시프트 연산자 */
            // int value = -8;
            // Console.WriteLine(1 << 3);
            // Console.WriteLine(32 >> 2);
            // Console.WriteLine(value >> 1);
            // Console.WriteLine(value >>> 1);

            // int flags = 1;
            // flags <<= 2;
            // Console.WriteLine(flags);
            
            /* 기타 연산자 */
            // int requestedSize = 35;
            // int pageSize = requestedSize > 20 ? 20 : requestedSize;
            // char first = 'A';
            // char second = 'B';
            // Console.WriteLine(pageSize);
            // Console.WriteLine(first < second ? "A가 먼저" : "B가 먼저");
            // Console.WriteLine($"{sizeof(char)}, {sizeof(int)}");

            // for (int left = 0, right = 2; left < right; left++, right--)
            // {
            //     Console.WriteLine($"{left}, {right}");
            // }

            /* 연산자 우선순위 */
            int flags = 0b_0010;
            int readFlag = 0b_0010;

            Console.WriteLine(3 + 4 * 2);
            Console.WriteLine((3 + 4) * 2);
            Console.WriteLine((flags & readFlag) != 0);
            Console.WriteLine(true || false && false);
        }
    }
}
