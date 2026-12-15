# 02.08. 사용자한테 얻은 정보를 변수에 저장

> **.NET 10 LTS C# 14**기준.

## 학습 목표

- 콘솔로 들어오는 한 줄과 문자·키 입력을 구분
- 숫자 타입 변환과 문자열 해석을 구분하고 입력 오류를 처리
- 2진수의 값과 표시 형식, `var`의 추론 타입, `default`의 기본값을 설명

## 8.1 문자열 입력 관련 메서드

지금까지 점수를 코드에 직접 적었다. `Console.ReadLine()`을 쓰면 실행 중 표준 입력에 한 줄을 읽는다. `25`을 입력하면 값은 `"25"`라는 문자열로 먼저 들어온다

| 메서드               | 반환 타입        | 사용 방식                                                        |
| -------------------- | ---------------- | ---------------------------------------------------------------- |
| `Console.ReadLine()` | `string?`        | 개행 문자를 뺀 한 줄을 반환. 더 읽을 줄이 없으면 `null`이다      |
| `Console.Read()`     | `int`            | 다음 UTF-16 코드 단위의 숫자값을 반환. 입력이 종료되면 `-1` 이다 |
| `Console.ReadKey()`  | `ConsoleKeyInfo` | 대화형 콘솔에 누른 키의 종류와 문자를 제공                       |

```csharp
Console.WriteLine("참가자 이름을 입력하세요.");
string? name = Console.ReadLine();

if (name is null)
{
    Console.WriteLine("입력이 종료됐습니다.");
}
else
{
    Console.WriteLine($"받은 값 [{name}]");
}
```

`유나`를 입력하면 `받은 값 [유나]`, Enter만 누르면 `받은 값 []`이 표시된다. 표준 입력이 끝나 읽을 줄이 없을 때 종료 메시지가 표시. **빈 줄은 입력을 읽은 결과**고 **입력 종료는 더 읽을 줄이 없는 상태**다. 파일이나 다른 프로그램에서 표준 입력으로 데이터를 보내는 경우에 남는다.

문자 단위 실습에서 `Console.Read()`롤 `A`를 읽으면 `65`를 얻는다. 키 입력이 필요한 대화형 실습에서 `Console.ReadKey(intercept: true)`를 호출해 입력한 문자 표시를 생략할 수 있음. 파일이나 파이프로 입력하는 실습에 `ReadLine()`을 써서 줄 단위 계약을 유지한다.

[교재 8.1](https://thebook.io/006890/0115/) · [Console.ReadLine](https://learn.microsoft.com/en-us/dotnet/api/system.console.readline) · [Console.ReadKey](https://learn.microsoft.com/en-us/dotnet/api/system.console.readkey)

## 8.2 형식 변환

요청에서 받은 문자열을 숫자로 바꾸는 일과, 이미 숫자인 값의 타입을 바꾸는 일은 실행 규칙이 다르다

| 코드                               | 하는 일                                 | 예                                             |
| ---------------------------------- | --------------------------------------- | ---------------------------------------------- |
| `long total = score;`              | 정수 형식의 범위를 넓힘                 | `int` 점수 `50`을 `long`에 할당                |
| `(int)12.9`                        | 숫자 타입을 명시적으로 변환             | 소수 부분을 0 방향으로 버려 `12`               |
| `int.Parse("25")`                  | 문자열을 정수로 해석                    | 형식 오류나 범위 초과가 있으면 예외            |
| `Convert.ToInt32(...)`             | 전달한 입력 타입에 맞는 오버로드로 변환 | 문자열 `"25"` -> `25`, `double` `12.9` -> `13` |
| `int.TryParse(raw, out int score)` | 문자열 해석의 성공 여부와 결과값을 전달 | 성공 시 `true`와 정수 값                       |

```csharp
int fromText = int.Parse("25");
int converted = Convert.ToInt32(12.9);
int cast = (int)12.9;

Console.WriteLine(fromText);
Console.WriteLine(converted);
Console.WriteLine(cast);
```

```text
25
13
12
```

`Convert.ToInt32(double)`은 가까운 정수로 반올림하고 정확히 가운데면 짝수 쪽을 선택한다. `2.5`와 `3.5`의 결과는 각각 `2`, `4`다. 입력이 문자열인 오버로드는 정수 텍스트를 해석하여 `"12.9"`를 같은 방식으로 반올림하지 않음. **어떤 입력 타입을 넘겼는지**먼저 확인

### 숫자로 읽는 일과 점수 규칙을 확인하는 일

```csharp
string rawScore = "101";
bool parsed = int.TryParse(rawScore, out int score);

Console.WriteLine($"변환 성공 {parsed}");
Console.WriteLine($"0~100 범위 {parsed && score >= 0 && score <= 100}");
```

```text
변환 성공 True
0~100 범위 False
```

`out int score`는 `TryParse`가 결과값을 이 변수로 전달한다는 뜻. 변호나 실패로 채워진 결과를 점수에 쓰기 전에 `bool` 반환값을 확인. 입력이 `"0"`이면 성공하면서 실제 점수가 0. `"abc"`나 `"2147483648"`은 오버로드에서 변환 실패가 된다. 이어서 `101`은 **정수 변환에 성공**하고 **게임 점수 검증에 실패**한다.

### 소수나 한 글자를 읽는 경우

`char.TryParse`는 입력이 UTF-16 코드 단위 하나에 해당하는지 확인

```csharp
bool rateParsed = decimal.TryParse("12.5", NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal rate);
bool modeParsed = char.TryParse("P", out char mode);

Console.WriteLine(FormattableString.Invariant($"{rateParsed} / {rate}"));
Console.WriteLine($"{modeParsed} / {mode}");
```

```text
True / 12.5
True / P
```

[교재 8.2](https://thebook.io/006890/0120/) · [Int32.TryParse](https://learn.microsoft.com/en-us/dotnet/api/system.int32.tryparse) · [Convert.ToInt32](https://learn.microsoft.com/en-us/dotnet/api/system.convert.toint32)

## 8.3 이진수 다루기

`0b`로 시작하는 숫자는 2진 리터럴이다. `0b0000_0101`에 4와 1을 나타내는 두 비트가 켜져 있으므로 값은 5다. `_`는 소스를 읽기 위한 구분자다. 정수 자체에 2진수로 적었는지 10진수로 적었는지와 앞자리 0이 몇 개 였는지가 따로 보존되지 않는다.

```csharp
int flags = 0b0000_0101;
string binary = Convert.ToString(flags, 2);

Console.WriteLine(flags);
Console.WriteLine(binary);
Console.WriteLine(binary.PadLeft(8, '0'));
Console.WriteLine(Convert.ToInt32("00000101", 2));
```

```text
5
101
00000101
5
```

`Convert.ToString(flags, 2)`는 2진 **문자열**을 만들고, `Convert.ToInt32("000000101", 2)`는 문자열을 정수로 읽는다.
`PadLeft`로 바꾸는 것은 표시 폭.

[교재 8.3](https://thebook.io/006890/0130/) · [교재 2진 리터럴](https://thebook.io/006890/0133/) · [C# 정수 리터럴](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/integral-numeric-types#integer-literals)

## 8.4 var 키워드로 암시적으로 형식화된 로컬 변수 만들기

`var`로 선언하면 컴파일러가 초기식으로부터 지역 변수의 타입을 정한다. 아래 `score`는 `int`로 추론, 이후에도 그 타입에 맞는 값만 저장할 수 있음

```csharp
var score = 25;
var scoreText = "25";
var unitFee = 12.50m;

score = 30;
Console.WriteLine($"{score.GetType().Name} / {score}");
Console.WriteLine(scoreText.GetType().Name);
Console.WriteLine(unitFee.GetType().Name);

// score = "30"; // int 변수에 문자열을 대입하면 컴파일 오류
// var pedning; // 추론할 조기식이 없으면 컴파일 오류
```

```text
Int32 / 30
String
Decimal
```

`var input = Console.ReadLine();`처럼 API 반환값을 쓰면 초기식 반환 타입을 따라 추론. 이때 입력이 종료되어 `null`일 수 있다는 API계약도 살핌. C#에서는 컴파일 시 정해진 타입을 먼저 확인.

[교재 8.4](https://thebook.io/006890/0135/) · [암시적으로 형식화된 지역 변수](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/implicitly-typed-local-variables)

## 8.5 변수의 기본값을 default 키워드로 설정하기

`default(int)`는 `int`의 기본값인 `0`을 만듬. 대상 타입이 선언에 드러나면 `int score = default;`처럼 타입 이름을 생략할 수 있음

| 타입          | 기본값  |
| ------------- | ------- |
| `int`, `long` | 숫자 0  |
| `bool`        | `false` |
| `char`        | `'\0'`  |
| `string?`     | `null`  |
| `int?`        | `null`  |

```csharp
int zeroScore = default;
int? pendingScore = default;
string? nickname = default;

Console.WriteLine(zeroScore);
Console.WriteLine(pendingScore is null);
Console.WriteLine(nickname is null);
```

```text
0
True
True
```

`default`를 직접 대입. 0점이 유효한 제출 결과인 경우 `int?`의 `null`로 미제출을 나타내면 화면과 집계에서 두 상태를 구분할 수 있음.

### 여러 값 튜플

튜플 리터럴. `(12, 18)`처럼 관련 있는 값을 한 묶음으로 만들고 이름 붙인 요소로 읽을 수 있음

```csharp
(int First, int Second) shots = (12, 18);
Console.WriteLine(shots.First);
Console.WriteLine(shots.Second);
```

```text
12
18
```

## 적용

두샷을 `12`, `18`로 고정

```csharp
using System.Globalization;

const int MinScore = 0;
const int MaxScore = 100;

Console.WriteLine("셋째 샷 점수를 입력하세요.");
string? raw = Console.ReadLine();

if (raw is null)
{
    Console.WriteLine("입력이 종료됐습니다.");
    return;
}

if (string.IsNullOrWhiteSpace(raw))
{
    Console.WriteLine("점수가 비어 있습니다.");
    return;
}

if (!int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int thirdShot))
{
    Console.WriteLine("정수로 읽을 수 없습니다.");
    return;
}

if (thirdShot < MinScore || thirdShot > MaxScore)
{
    Console.WriteLine("점수는 0~100 범위여야 합니다.");
    return;
}

int totalScore = 12 + 18 + thirdShot;
Console.WriteLine($"합계 {totalScore}점");
```

아래는 첫 안내문 다음에 프로그램이 출력하는 결과다. 각 행은 `dotnet run`을 따로 실행해 확인한다.

| 셋째 샷으로 전달한 입력          | 예상 출력                       |
| -------------------------------- | ------------------------------- |
| `20`                             | `합계 50점`                     |
| `25`                             | `합계 55점`                     |
| `0`                              | `합계 30점`                     |
| Enter만 누른 빈 줄               | `점수가 비어 있습니다.`         |
| `abc` 또는 `2147483648`          | `정수로 읽을 수 없습니다.`      |
| `101` 또는 `-1`                  | `점수는 0~100 범위여야 합니다.` |
| 입력 줄 없이 표준 입력 종료(EOF) | `입력이 종료됐습니다.`          |
