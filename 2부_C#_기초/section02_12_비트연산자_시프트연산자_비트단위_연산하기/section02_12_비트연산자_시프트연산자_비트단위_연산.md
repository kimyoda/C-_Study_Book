# 02.12. 비트 연산자와 시프트 연산자로 비트 단위 연산

> **.NET 10 LTS C# 14**기준.

## 학습 목표

- 정수를 비트 묶음으로 읽고 마스크로 특정 상태를 설정·해제한다
- 왼쪽·오른쪽 시프트에서 비어 있는 자리를 무엇으로 채우는지 확인
- 조건 연산자, 반복 초기식의 쉼표, `sizeof`를 구분하고 괄호로 의도를 드러낸다

## 12.1 비트 연산자

정수형의 각 비트를 자리별로 처리할 수 있음. `&`는 두 비트가 모두 1인 곳을 남기고, `|`는 하나라도 1인 곳을 1로 만든다. `^`는 서로 다른 곳에 1을 만든다. `~`는 모든 자리를 반전한다

```csharp
int current = 0b_0010_1010;
int mask = 0b_0000_1000;

Console.WriteLine((current & mask).ToString("B8"));
Console.WriteLine((current | 0b_0000_1000).ToString("B8"));
Console.WriteLine((current ^ mask).ToString("B8"));
Console.WriteLine((~current & 0xFF).ToString("B8"));
```

**출력**

```text
00001000
00101010
00100010
11010101
```

`B8`은 최소 8자리로 표시. `current`는 `int`이므로 `~current`는 폭 전체를 반전. 마지막 줄에서 `0xFF`와 AND해서 하위 8비트만 관찰. 비트 마스크는 플래그 확인, 설정, 해제에 사용할 수 있음

[교재 12.1](https://thebook.io/006890/0177/)

## 12.2 시프트 연산자

`1 << n`은 오른쪽 끝을 0번으로 셌을 때 `n`번 비트에 1을 놓는 방법. `<<`로 왼쪽, `>>`로 오른쪽에 이동. 부호 있는 `int`의 `>>`는 비어 있는 왼쪽을 기존 부호 비트로 채우고, C# 11부터 쓸 수 있는 `>>>`는 0으로 채운다

```csharp
int value = -8;
Console.WriteLine(1 << 3);
Console.WriteLine(32 >> 2);
Console.WriteLine(value >> 1);
Console.WriteLine(value >>> 1);

int flags = 1;
flags <<= 2;
Console.WriteLine(flags);
```

**출력**

```text
8
8
-4
2147483644
4
```

`32 >> 2`에서 실제 결과는 `8`다. `int`에 시프트 수는 하위 5비트만 사용하므로 `1 << 32`는 `1 << 0`과 같은 결과를 냈다. 외부에서 비트 번호를 받는 API면 `0~31` 등의 계약을 따로 검증

[교재 12.2](https://thebook.io/006890/0182/) · [Microsoft Learn · 비트 및 시프트](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators)

## 12.3 기타 연산자

조건 연산자 `조건 ? 참일 때의 값 : 거짓일 때의 값`는 둘 중 한 식만 평가. 아래에서 최대 페이지 크기를 제한. 하한까지 필요하면 `Math.Clamp`처럼 양쪽 경계를 드러내는 API도 사용할 수 있음

```csharp
int requestedSize = 35;
int pageSize = requestedSize > 20 ? 20 : requestedSize;
char first = 'A';
char second = 'B';
Console.WriteLine(pageSize);
Console.WriteLine(first < second ? "A가 먼저" : "B가 먼저");
Console.WriteLine($"{sizeof(char)}, {sizeof(int)}");

for (int left = 0, right = 2; left < right; left++, right--)
{
    Console.WriteLine($"{left}, {right}");
}
```

**출력**

```text
20
A가 먼저
2, 4
0, 2
```

| 구문        | 쓰이는 자리                                           |
| ----------- | ----------------------------------------------------- |
| `? :`       | 조건에 따른 결과값 선택                               |
| `,`         | 위 `for`의 같은 타입 변수 선언이나 여러 증감식을 구분 |
| `sizeof(T)` | 예제에 기본 값 형식의 바이트 크기 확인                |

쉼표는 C#에서 JavaScript처럼 일반 표현식 전체를 이어 붙이는 콤마 연산자로 쓸 수 없음. `sizeof(char)`의 2는 UTF-16 코드 단위 크기이고 문자열을 UTF-8로 전송할 때 바이트 수는 별도.

[교재 12.3](https://thebook.io/006890/0185/) · [sizeof 예제](https://thebook.io/006890/0190/)

## 12.4 연산자 우선순위

우선순위는 어떤 식을 한 덩어리로 읽을지 결정. 곱셈은 덧셈보다 먼저 묶인다. 괄호는 실제 코드에 개발자가 의도한 묶음을 보여준다. 결합 방향과 피연산자가 평가되는 순서는 별도 개념

```csharp
int flags = 0b_0010;
int readFlag = 0b_0010;

Console.WriteLine(3 + 4 * 2);
Console.WriteLine((3 + 4) * 2);
Console.WriteLine((flags & readFlag) != 0);
Console.WriteLine(true || false && false);
```

**출력**

```text
11
14
True
True
```

`flags & readFlag != 0`처럼 괄호를 빼면 `!=`가 먼저 묶여 이 예의 타입에서 잘못된 식이 된다. 마스크를 적용한 뒤 결과를 비교한다는 순서를 괄호에 적어둔다

[교재 12.4](https://thebook.io/006890/0191/) · [Microsoft Learn · 연산자 우선순위](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/)
