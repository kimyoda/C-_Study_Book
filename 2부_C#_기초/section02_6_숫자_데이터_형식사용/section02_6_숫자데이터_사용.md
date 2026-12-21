# 02.6. 숫자 데이터 형식 사용

> **.NET 10 LTS C# 14**기준.

## 학습 목표

- 저장 범위, 부호, 필요한 소수 자릿수를 보고 숫자 타입을 고른다
- 계산 도중 일어나는 오버플로우와 정수 나눗셈의 결과를 확인
- `float`, `double`, `decimal`을 사용하는 상황과 리터럴의 접미사를 구분

## 6.1 숫자 데이터 형식

결과를 집계할 때 **원소의 타입**, **연산 도중 필요한 범위**, **최종 결과의 타입**을 각각 생각. 개별 점수가 작은 정수여도 여러 날짜의 합계는 더 큰 범위가 필요할 수 있음. 평균에 소수 부분도 생긴다

| 저장할 값                         | 고려 타입 | 선택 이유                                       |
| --------------------------------- | --------- | ----------------------------------------------- |
| 한 샷의 점수, 한 플레이 시도 횟수 | `int`     | 기능에서 필요한 범위 정수를 표현할 수 있음      |
| 여러 날 동안 기록한 총 조회 수    | `long`    | `int`의 최댓값을 넘는 정수를 저장할 수 있음     |
| 기하 계산이나 측정 거리           | `double`  | 매우 크거나 작은 값을 비롯해 소수 근샷값을 표현 |
| 소수 단위가 있는 요율, 정산 금액  | `decimal` | 10진 소수의 정밀도가 필요한 계산에 적합         |

Node.js 일반적인 `number`를 쓸 때와 달리 C#에서는 정수와 실수 타입을 선택. Node.js 클라이언트가 C#에서 반환한 큰 `long` ID를 읽는 상황에서 전송 형식도 확인. 예를 들어 `9_007_199_254_740_993`을 JS `number`로 정확히 다룰 수 없어, ID의 정확한 표기가 중요하면 문자열로 전송하는 계약을 검토.

[교재 6.1](https://thebook.io/006890/0083/) · [JavaScript의 안전한 정수 범위](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Number/MAX_SAFE_INTEGER)

## 6.2 정수 데이터 형식

정수 타입은 저장할 비트 수와 음수 허용 여부가 정햊 ㅕ있음. 표에 있는 크기는 타입 하나가 사용하는 값의 비트 폭이다

| 부호 있음 | 부호 없음 |   너비 | 범위 예                              |
| --------- | --------- | -----: | ------------------------------------ |
| `sbyte`   | `byte`    |  8비트 | `sbyte`는 -128~127, `byte`는 0~255   |
| `short`   | `ushort`  | 16비트 | `short`는 -32,768~32,767             |
| `int`     | `uint`    | 32비트 | `int`는 -2,147,483,648~2,147,483,647 |
| `long     | `ulong`   | 64비트 | `long`은 약 -922경~922경             |

타입에 정의된 정확한 경계값은 `MinValue`와 `MaxValue`로 읽을 수 있음. `nint`와 `nuint`의 비트 폭은 실행 프로세스의 포인터 크기에 따라 32비트 또는 64비트다.

```csharp
Console.WriteLine(byte.MinValue);
Console.WriteLine(byte.MaxValue);
Console.WriteLine(int.MaxValue);
Console.WriteLine(long.MaxValue);
```

```text
0
255
2147483647
9223372036854775807
```

`byte` 두 개를 더하는 일반적인 식의 결과 타입은 `int`다. 입력에 저장된 너비와 연산 결과의 타입을 구분하면 다음 예제 오버플로도 추적하기 쉬워진다

[교재 6.2](https://thebook.io/006890/0084/) · [C# 기본 제공 정수 형식](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/integral-numeric-types)

## 6.3 부호 있는 정수 데이터 형식

점수 보정에 `-3`처럼 빼야 할 값이 있으면 부호 있는 정수를 사용. 연산이 타입의 범위를 넘어갈 때에 **어떤 동작이 필요한지** 결정한다. `checked`는 범위를 넘어가는 정수 연산을 예외로 드러내며, `unchecked`에서 아래처럼 고정 폭을 넘어간 결과가 순환한다

```csharp
int latestCount = int.MaxValue;
Console.WriteLine(unchecked(latestCount + 1));

try
{
    Console.WriteLine(checked(latestCount + 1));
}
catch (OverflowException)
{
     Console.WriteLine("정수 범위 초과");
}
```

```text
-2147483648
정수 범위 초과
```

예제 `try/catch`는 발생한 예외 종류를 확인하기 위한 구문.

### 저장 변수를 넓힐 때 연산도 함께 확인

```csharp
int seconds = 3_000_000;
long convertedAfter = unchecked(seconds * 1_000);
long widenedBefore = (long)seconds * 1_000;

Console.WriteLine(convertedAfter);
Console.WriteLine(widenedBefore);
```

```text
-1294967296
3000000000
```

첫 번째 식에서 두 `int`를 먼저 곱한 뒤 결과를 `long`에 저장한다. 두 번째 식에서 곱셈 전에 한 항을 `long`으로 변환해 곱셈이 넓은 타입에서 일어난다. 수치가 예상보다 작거나 음수로 보이면 **계산식 안의 타입**부터 확인.

[교재 6.3](https://thebook.io/006890/0087/) · [checked와 unchecked](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/checked-and-unchecked)

## 6.4 부호 없는 정수 데이터 형식

`byte`, `ushort`, `uint`, `ulong`은 0과 양의 정수를 표현. 입력 값이 0~255로 고정된 파일의 한 바이트를 읽거나 플래그 같은 비트 표현에 활용할 수 있음

```csharp
byte rawA = 200;
byte rawB = 100;
int sum = rawA + rawB;

uint attempts = 0;
Console.WriteLine(sum);
Console.WriteLine(unchecked(attempts - 1u));
```

```text
300
4294967295
```

`rawA`와 `rawB` 각각은 `byte` 범위에 들어간다. 두 값의 덧셈 결과는 `int`이므로 `300`을 표현할 수 있음. `uint`의 `0`에서 `1`을 빼면 위의 `unchecked` 예제처럼 큰 값이 된다. '남은 횟수는 0 밑으로 내려갈 수 없다'는 업무 조건은 차감 전에 검사.

[교재 6.4](https://thebook.io/006890/0089/) · [교재 byte 범위](https://thebook.io/006890/0091/)

## 6.5 실수 데이터 형식

| 타입      | 대략적인 유효 숫자 | 예                                   |
| --------- | ------------------ | ------------------------------------ |
| `float`   | 6~9자리            | 좌표가 `float`인 게임 엔진 API, 연동 |
| `double`  | 15~17자리          | 거리나 비율의 일반적인 수치 계산     |
| `decimal` | 28~29자리          | 10진 단가, 요율, 정산                |

`float`와 `double`은 2진 부동소수점 방식. `0.1`처럼 10진 표기로 간단한 값도 2진법에서는 반복될 수 있어 근삿값으로 저장. `decimal`은 `0.1m` 같은 유한한 10진 소수를 지정된 정밀도 범위에 정확히 표현할 수 있음. `1m / 3m`처럼 끝나지 않은 결과에 정밀도 제한이 있음.

```csharp
double approximate = 0.1 + 0.2;
decimal decimalSum = 0.1m + 0.2m;

Console.WriteLine(approximate == 0.3);
Console.WriteLine(decimalSum == 0.3m);
```

```text
False
True
```

측정값을 비교할 때 허용할 오차는 업무의 단위와 값의 크기에 맞춰 정한다. 화폐 계산에 **언제 어떤 방식으로 반올림하는지** 정한다.
예를 들어 두 소수 자리에 `1.005m`을 처리할 때 가운데 값을 짝수 쪽으로 처리하면 `1.00`, 0에서 먼 쪽으로 처리하면 `1.01`이 된다.

[교재 6.5](https://thebook.io/006890/0092/) · [C# 기본 제공 실수 형식](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/floating-point-numeric-types)

## 6.6 숫자 형식의 리터럴 값에 접미사 붙이기

접미사는 숫자 리터럴에서 값의 타입을 표시. 대문자 `L`을 써서 숫자 `1`과 구별. 접미사가 없는 정수 리터럴은 값의 범위에 따라 기본 정수 형식 중 하나가 되고, `12.5` 같은 실수 리터럴은 기본적으로 `double`이다

| 표기    | 타입      | 읽는 법                    |
| ------- | --------- | -------------------------- |
| `12`    | `int`     | 이 범위의 일반적인 정수    |
| `12L`   | `long`    | 넓은 범위의 부호 있는 정수 |
| `12U`   | `uint`    | 이 범위의 부호 없는 정수   |
| `12UL`  | `ulong`   | 넓은 범위의 부호 없는 정수 |
| `12.5F` | `float`   | 단정밀도 2진 부동소수점    |
| `12.5D` | `double`  | 배정밀도 2진 부동소수점    |
| `12.5M` | `decimal` | 10진 소수에 사용하는 형식  |

```csharp
Console.WriteLine(50 / 3);
Console.WriteLine(FormattableString.Invariant($"{50 / 3.0:F2}"));
Console.WriteLine(FormattableString.Invariant($"{50m / 3m:F2}"));
```

```text
16
16.67
16.67
```

`50 / 3`은 정수끼리 먼저 나누므로 소수 부분이 버려진다. `3.0`은 `double`이라 두 번째 식은 실수 나눗셈으로 계산. `m`을 붙인 세 번째 식은 `decimal` 나눗셈. `F2`는 화면에 보일 자릿수를 맞추는 서식. 큰 값을 작은 정수 타입으로 옮기거나, `long`을 오차가 생길 수 있는 실수 타입으로 변환할 때 범위와 정밀도를 확인

[교재 6.6](https://thebook.io/006890/0098/) · [기본 제공 숫자 변환](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/numeric-conversions)

## 적용

세 샷의 합계는 정수로 표시, 평균은 소수 두 자리로 표시. 10진 단가가 있는 예시를 추가해 합계, 평균, 정산 금액이 각기 어떤 타입을 쓰는지 비교

```csharp
int totalScore = 12 + 18 + 20;
int shotCount = 3;
double averageScore = (double)totalScore / shotCount;

decimal unitFree = 12.50m;
decimal totalFree = unitFree * shotCount;

Console.WriteLine($"합계 {totalScore}점");
Console.WriteLine(FormattableString.Invariant($"평균 {averageScore:F2}점"));
Console.WriteLine(FormattableString.Invariant($"이용료 {totalFree:F2}"));
```

```text
합계 50점
평균 16.67점
이용료 37.50
```

## Node.js·NestJS에 보는 C#과 차이

- **Node.js / JavaScript** · C#에서 `int count = int.MaxValue;`를 선언하고 `checked(count + 1)`을 실행하면 `OverflowException`이 발생. Node.js의 `number`는 배정밀도 부동소수점이어서 `2_147_483_647 + 1`을 표현할 수 있음. JavaScript의 안전 정수 상한은 `9_007_199_254_740_991`이고, 더 큰 정수의 정확한 게산에 `bigint`를 쓴다. 금액 계산에 C#의 `0.1m + 0.2m`이 정확히 0.3이고, JavaScript의 `0.1 + 0.2`는 `0.30000000004`다.

- **NestJS / TypeScript** · `number`에도 JavaScript의 범위와 정밀도가 적용. 점수는 정수 및 범위를 검사, 큰 DB ID를 JavaScript 클라이언트와 교환할 때 처음부터 문자열로 계약할 수 있음. 예를 들어 `"9007199254740993"`을 받은 뒤 내부에서 `BigInt()`로 계산, JSON에 응답할 때 다시 문자열로 보낸다. 기본 JSON 직렬화에 `bigint`를 바로 넘기면 오류가 난다.
