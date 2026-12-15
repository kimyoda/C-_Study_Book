# 02.13. 제어문 소개 및 if/else문

> **.NET 10 LTS C# 14**기준.

## 학습 목표

- 순차 실행, 분기, 반복을 업무 흐름에 대응
- 독립적인 `if` 여러 개와 서로 배타적인 `if / else if / else`를 구분
- 입력 형식 검사, 업무 범위 검사, 업무 판단을 순서대로 배치

## 13.1 제어문

프로그램은 위에서 아래로 실행하다가 조건이나 반복이 있으면 다음 실행 위치를 바꿀 수 있음

| 흐름 | 일                                              | 예                               |
| ---- | ----------------------------------------------- | -------------------------------- |
| 순차 | 작업을 정해진 차례로 실행                       | 읽기 -> 보너스 더하기 -> 저장    |
| 선택 | 조건에 맞는 경로로 진행                         | 조건을 충족하면 보너스 지급      |
| 반복 | 정해진 횟수 또는 조건에 따라 작업을 되풀이 한다 | 샷마다 점수 합산                 |
| 이동 | 진행 중인 경로를 종료하거나 건너뛴다            | 일치하는 기록을 찾으면 검색 종료 |

제어문으로 프로그램 경로를 정할 때에 각 경로에서 어떤 값을 읽고 바꾸는지 찾는다. 같은 출력을 만드는 두 경로도 로그나 저장 작업의 순서가 다르면 다른 프로그램이다

```csharp
int[] shots = [12, 18, 20];
int total = 0;
foreach (int shot in shots)
{
    total += shot;
}

if (total >= 50)
{
     Console.WriteLine("목표 달성");
}

Console.WriteLine($"합계: {total}");
```

**출력**

```text
목표 달성
합계: 50
```

`목표 달성` 다음 줄에 `합계: 50`. 배열의 모든 값을 반복해서 더한 뒤, 조건에 따라 메시지를 쓰고, 마지막 합계는 실행 순서에 따라 항상 출력한다.

## 13.2 순차문: 순서대로 실행

앞 단계 계산이 다음 단계의 입력이 도리 수 있음. 현재 점수를 저장할 변수와 필요한 시점에 계산한 결과를 구분

```csharp
int score = 30;
Console.WriteLine($"기본: {score}");
score += 15;
int withStageBonus = score;
score += 5;
Console.WriteLine($"스테이지 반영: {withStageBonus}");
Console.WriteLine($"최종: {score}");
```

**출력**

```text
기본: 30
스테이지 반영: 45
최종: 50
```

`withStageBonus`는 그 줄에서 관찰한 값. 기록하는 위치를 다음 보너스 적용 뒤로 옮기면 중간 값이 달라짐. DB에 저장하기 전 최종 값을 만들고, 로그에 중간값이 필요하면 계산 지점을 분명히 적는다

## 13.3 조건문: if 문과 가지치기

`if`는 괄호 안의 조건이 참일 때 블록을 실행. 조건이 거짓이면 블록을 건너뜀. 이후에 있는 문장은 어느 경우든 계속 실행될 수 있음

```csharp
int score = 59;
bool alreadyRewarded = false;

if (score >= 60 && !alreadyRewarded)
{
    Console.WriteLine("보상 요청");
}
Console.WriteLine("처리 종료");
```

**출력**

```text
처리 종료
```

`score`가 60이고 `alreadyRewared`가 거짓이면 보상 문장도 실행. 할당이나 기록 변경이 필요한 작업을 조건 블록으로 묶으면, 조건이 거짓일 때 어느 동작까지 건너뛰는지 읽기 쉽다. `!alreadyRewarded`는 이전에 지급하지 않았다는 뜻

## 13.4 else 문

`if / else if / else`는 위에서부터 조건을 평가, **처음 참이 된 조건 하나**를 실행. 조건을 좁은 범위부터 놓거나 겹치지 않게 작성하면 높은 등급이 낮은 등급에 먼저 잡히는 일을 줄일 수 있음

```csharp
int score = 92;
string grade;

if (score >= 90)
{
    grade = "A";
}
else if (score >= 80)
{
    grade = "B";
}
else
{
    grade = "C";
}

Console.WriteLine(grade);
```

**출력**

```text
`A`
```

`score >= 80`을 맨 앞에 두면 92점은 B가 된다. 독립된 두 조건문으로 표현하면 92점이 두 조건을 모두 통과할 수 있음. **하나의 등급 선택**과 **복수 조건을 각각 처리**하는 업무를 코드에 구분

## 13.6 조건문을 사용한 조건 처리 전체 정리

입력 검증을 하나의 긴 식에 몰아두면 어떤 규칙에서 실패했는지 알기 어렵다. 먼저 숫자로 해석, 이어서 범위를 확인한 다음 등급을 정한다

```csharp
foreach (string raw in new[] {"abc", "101", "90", "60", "59"})
{
    if (!int.TryParse(raw, out int score))
    {
        Console.WriteLine($"{raw}: 정수 형식 오류");
    }
    else if (score is < 0 or > 100)
    {
        Console.WriteLine($"{raw}: 점수 범위 오류");
    }
    else if (score >= 90)
    {
        Console.WriteLine($"{raw}: 우수");
    }
    else if (score >= 60)
    {
        Console.WriteLine($"{raw}: 통과");
    }
    else
    {
        Console.WriteLine($"{raw}: 재도전");
    }
}
```

**출력**

```text
abc: 정수 형식 오류
101: 점수 범위 오류
90: 우수
60: 통과
59: 재도전
```

`TryParse`가 성공한 분기에서 점수 값을 의미 있게 사용. API에 입력 검사와 도메인 판단을 서로 다른 메서드로 옮길 수 있음.

[교재 13.6](https://thebook.io/006890/0223/) · [TryParse를 조건문에 적용](https://thebook.io/006890/0225/) · [Microsoft Learn · 선택문](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/selection-statements)
