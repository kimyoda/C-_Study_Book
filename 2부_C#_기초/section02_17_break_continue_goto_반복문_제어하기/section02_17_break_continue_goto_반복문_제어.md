# 02.17. break, continue, goto로 반복문 제어

> **.NET 10 LTS C# 14**기준.

## 학습 목표

- 현재 반복을 건너뛸지 전체 반복을 끝낼지 구분
- 중첩 반복문에서 동작의 범위를 확인
- 레이블 이동을 읽고 검색 성공을 `return`으로 표현하는 방법 비교

## 17.1 break 문

`break`는 가장 가까운 반복문 또는 `switch`를 끝냄. 중첩 반복문에서 안쪽 `break`를 실행하면 안쪽 반복만 종료

```csharp
int total = 0;
for (int value = 1; value <= 10; value++)
{
    total += value;
    if (total >= 22)
    {
        Console.WriteLine($"멈춘 값: {value}");
        break;
    }
}
Console.WriteLine($"누적: {total}");
```

**출력**: `멈춘 값: 7` 다음 줄에 `누적: 28`

6까지 더하면 21이어서 계속 진행. 7을 더하면서 처음 기준에 도달. 요구사항이 "22를 넘기 전에 멈춘다"라면 더하기 전에 `total + value`를 검사.

```text
멈춘 값: 7
누적: 28
```

[교재 17.1](https://thebook.io/006890/0267/) · [누적 합의 종료 조건](https://thebook.io/006890/0270/)

## 17.2 continue 문으로 코드 건너뛰기

`continue`는 현재 회차의 아래 코드를 건너뛴다

```csharp
int sum = 0;
for (int value = 1; value <= 10; value++)
{
    if (value % 3 == 0)
    {
        continue;
    }
    sum += value;
    }
Console.WriteLine(sum);
```

**출력**: `37`, `3`, `6`, `9`를 제외. 거래 행 중 상태가 취소인 항목을 건너뛰고 나머지 금액을 합할 때에 같은 구조로 읽을 수 있음

```text
37
```

## 17.3 goto로 프로그램 흐름을 원하는대로 바꾸기

`goto Done;`은 해당 범위에 보이는 `Done:` 레이블로 실행 위치를 이동. 아래는 중첩 검색에 특정 칸을 만나면 두 반복문 모두를 지나 종료 문구로 이동하는 예

```csharp
for (int row = 0; row < 3; row++)
{
    for (int col = 0; col < 3;  col++)
    {
        if (row == 1 && col == 1)
        {
            goto Done;
        }
        Console.WriteLine($"{row}, {col}");
     }
}

    Done:
    Console.WriteLine("탐색 끝");
```

**출력**: `0,0`, `0,1`, `0,2`, `1,0`, `탐색 끝`이 한 줄씩 나온다

```text
0, 0
0, 1
0, 2
1, 0
탐색 끝
```

C# 14를 기준으로 안쪽 `break`를 쓰면 바깥 반복은 계속된다. 검색 자체를 메서드로 옮기면 성공 위치를 `return`하고 두 반복문을 한 번에 끝내는 구조로 표현할 수 있음. 레이블이 중간 곳곳에 있으면 제어 흐름을 추적할 경로가 많아지므로 목적과 도착 위치를 함께 읽는다

[교재 17.3](https://thebook.io/006890/0273/) · [Microsoft Learn · 점프문](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/jump-statements)
