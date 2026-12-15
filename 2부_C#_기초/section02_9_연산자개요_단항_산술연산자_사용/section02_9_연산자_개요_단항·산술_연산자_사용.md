# 02.09. 연산자 개요 및 단항·산술 연산자 사용

> **.NET 10 LTS C# 14**기준.

## 학습 목표

- 단항·이항·조건 연산자가 사용하는 피연산자 수를 구분
- 나눗셈을 먼저 수행할 지 형식을 먼저 변환할 지 정한다
- 숫자 덧셈과 문자열 연결이 한 식에 있을 때 결과를 설명

## 9.1 연산자

연산자는 값에 어떤 동작을 적용할지 나타낸다. 연산자가 사용하는 값을 **피연산자**라고 한다. `score + bonus`에 연산자는 `+`, 피연산자는 `score`와 `bonus`다. `score + bonus` 전체가 하나의 식이고 평가하면 결과값이 된다

| 형태        | 피연산자 수 | 예                         | 결과                                 |
| ----------- | ----------- | -------------------------- | ------------------------------------ |
| 단항        | 1개         | `-score`                   | 숫자 부호를 바꾼다                   |
| 이항        | 2개         | `score + bonus`            | 두 값을 더한다                       |
| 조건 연산자 | 3개         | `passed ? "통과" : "대기"` | 조건에 따라 두 결과 중 하나를 고른다 |

```csharp
int score = 42;
int bonus = 5;

int total = score + bonus;
bool passed = total >= 45;

Console.WriteLine($"{total}: {passed}");
```

**출력**: `47: True`

`+`의 결과는 정수고 `>=`의 결과는 `bool`이다. 연산에 들어가는 타입과 연산이 되돌려 주는 타입을 따로 읽으면 대입에 필요한 타입을 고르기 쉽다

## 9.2 단항 연산자

단항 `+`는 숫자의 부호를 그대로 둔다. 단항 `-`는 숫자의 부호를 반대로 바꾼다. `a - b`의 `-` 두 수를 빼는 이항 연산자므로 같은 기호도 위치에 따라 다르게 읽는다

```csharp
int adjustment = -7;

Console.WriteLine(+adjustment);
Console.WriteLine(-adjustment);
Console.WriteLine(20 - adjustment);
```

**출력**: `-7`, `7`, `27`이 한 줄씩 나옴

**범위 확인**: `int.MinValue` 양수 절댓값은 `int` 최댓값보다 1 크다. 경계를 포함하는 연산이면 부호를 바꾸기 전에 `-(long)value`로 넓히거나 `checked`로 범위 오류를 확인. `!`는 불리언 부정, `~`는 비트 반전으로 각각 확인

## 9.3 변환 연산자: () 기호로 데이터 형식 변환

`(int)`를 앞에 붙이면 지정한 타입으로 명시적 변환을 시도. 유한하며 정수 범위 안인 실수를 `int`로 변환하면 소수 부분을 버려 **0 방향**으로 이동. 결과를 반올림하는 일은 `Math.Round` 같은 별도 연산

```csharp
int distance = 17;
int attempts = 4;
decimal convertedAfter = (decimal)(distance / attempts);
decimal convertedBefore = (decimal)distance / attempts;

Console.WriteLine((int)-3.9);
Console.WriteLine(convertedAfter.ToString("F2", CultureInfo.InvariantCulture));
Console.WriteLine(convertedBefore.ToString("F2", CultureInfo.InvariantCulture));
```

**출력**

```text
-3
4.00
4.25
```

첫 나눗셈은 두 피연산자가 정수라 이미 `4`를 만들어 놓는다. 둘째 나눗셈은 첫 피연산자를 `decimal`로 만든 뒤 실행. 문자열 `"17"`을 해석하는 데 `TryParse`를 사용

[교재 9.3](https://thebook.io/006890/0145/) · [Microsoft Learn · 숫자 변환](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/numeric-conversions)

## 9.4 산술 연산자

| 연산        | 예       | 결과 |
| ----------- | -------- | ---- |
| 덧셈        | `17 + 4` | 21   |
| 뺄셈        | `17 - 4` | 13   |
| 곱셉        | `17 * 4` | 68   |
| 정수 나눗셈 | `17 / 4` | 4    |
| 나머지      | `17 % 4` | 1    |

```csharp
int records = 53;
int batchSize = 10;
int fullBatches = records / batchSize;
int remaining = records % batchSize;
int totalBatches = fullBatches + (remaining > 0 ? 1 : 0);

Console.WriteLine($"완전한 배치: {fullBatches}");
Console.WriteLine($"나머지 레코드: {remaining}");
Console.WriteLine($"총 배치: {totalBatches}");
Console.WriteLine(-17 % 4);
```

**출력**

```text
완전한 배치: 5
나머지 레코드: 3
총 배치: 6
-1
```

정상적으로 계산할 수 있는 정수 나눗셈에 `a == (a / b) * b + a % b` 관계를 통해 몫과 나머지를 확인할 수 있음. C# 정수 나머지는 결과가 0이 아닐 때 왼쪽 피연산자 부호를 따른다. 배치 크기에 0이 들어올 수 있으면 나누기 전에 검증. 실행 중 정수인 제수가 0이면 `DivideByZeroException`이 발생, `10 / 0`처럼 컴파일 시점에 알 수 있는 식은 빌드 오류가 난다.

[교재 9.4](https://thebook.io/006890/0146/) · [Microsoft Learn · 산술 연산자](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/arithmetic-operators)

## 9.5 문자열 연결 연산자

숫자끼리 더하면 산술 덧셈이 된다. 계산하는 두 항 가운데 문자열이 오면 문자열 연결을 사용할 수 있음. 같은 우선순위 이항 `+`가 이어지면 왼쪽부터 묶이므로 문자열을 어디에 두느냐에 따라 결과가 달라짐

```csharp
int baseScore = 10;
int bonus = 5;

Console.WriteLine("점수: " + baseScore + bonus);
Console.WriteLine("점수: " + (baseScore + bonus));
Console.WriteLine($"점수: {baseScore + bonus}");
```

첫 줄은 `"점수: 10"`이 만들어진 다음 `5`가 이어 붙는다. 계산을 먼저 끝내면 괄호로 범위를 묶거나 보간식의 중괄호 안에 계산을 둔다. 로그에서 `requestId`처럼 앞자리 0을 유지하는 값은 문자열로 보존
