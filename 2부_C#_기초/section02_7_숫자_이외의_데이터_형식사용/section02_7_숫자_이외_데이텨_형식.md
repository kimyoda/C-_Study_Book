# 02.07. 숫자 이외 데이터 형식 사용

> **.NET 10 LTS C# 14**기준.

## 학습 목표

- `char`, `string`, `bool`로 서로 다른 의미 값을 저장
- 문자열 호출이 반환하는 값, 비교 방식, 길이의 단위를 확인
- `const`와 실행 중에 읽는 값을 구분
- C# 키워드와 .NET 형식 이름의 관계, `object`에 정수를 넣을 때 동작을 설명

## 7.1 문자 데이터 형식

`char` 리터럴은 작은따옴표로 감싼다. `'P'`는 문자 한 코드 단위, `"P"`는 길이가 1인 문자열이다. 참가 등급이나 모드 코드를 영문 한글자로 정했다면 `char`를 사용할 수 있음

```csharp
char modeCode = 'P';
char grade = 'A';

Console.WriteLine($"모드 코드 {modeCode}, 등급 {grade}");
Console.WriteLine(char.IsLetter(modeCode));
```

```text
모드 코드 P, 등급 A
True
```

`char` 하나는 UTF-16 코드 단위 하나다. 화면에서 하나로 보이는 문자가 코드 단위 여러 개로 표현될 수 있음. 예를 들어 `"😀".Length`는 `2`다. 모드 코드에 허용할 영문 범위가 있으면 길이와 허용 문자를 확인.

[교재 7.1](https://thebook.io/006890/0101/) · [C# char](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/char)

## 7.2 문자열 데이터 형식

`string`에 문자 여러 개를 담는다. 결과를 변수로 보관하고 **가공, 비교, 길이 검사**에 사용

### 가공한 결과를 받아 쓰기

문자열은 불변. `Trim()`이나 `Replace()`는 가공한 결과를 반환, 반환값을 사용해야 화면이나 비교에 반영. 원본 값을 보관하면 입력 그대로의 표현과 가공한 표시 값을 함께 확인할 수 있음

```csharp
string rawName = "   유나   ";
string displayName = rawName.Trim();

Console.WriteLine($"[{rawName}]");
Console.WriteLine($"[{displayName}]");
Console.WriteLine(displayName.Length);
```

```text
[   유나   ]
[유나]
2
```

### 고정 코드와 표시 이름에 맞는 비교 기준 정하기

상태 코드에 영문 대소문자를 구분하지 않은 규칙이 있으면 `StringComparison.OrdinalIgnoreCase`로 드러낼 수 있음. 이름을 사용자 정렬 순서에 맞춰 표시해야 하는 작업에서 문화권에 따른 비교 규칙을 별도로 정한다

```csharp
string inputMode = "  practice  ";
string mode = inputMode.Trim();

Console.WriteLine(mode == "PRACTICE");
Console.WriteLine(string.Equals(mode, "PRACTICE", StringComparison.OrdinalIgnoreCase));
```

```text
False
True
```

`string.Length`는 UTF-16 코드 단위 수. 파일 형식이나 네트워크 규격에 바이트 제한을 요구하면 해당 인코딩의 바이트 수를 확인. 화면에서 인식하는 글자 수가 필요하다면 텍스트 요소를 세는 `StringInfo`를 고려. 아래 같은 문자열에 세 기준이 각각 다른 결과를 준다

```csharp
string name = "유나😀";
Console.WriteLine(name.Length);
Console.WriteLine(new StringInfo(name).LengthInTextElements);
Console.WriteLine(Encoding.UTF8.GetByteCount(name));
```

```text
4
3
10
```

[.NET의 문자 인코딩](https://learn.microsoft.com/en-us/dotnet/standard/base-types/character-encoding-introduction) · [.NET 문자열 비교](https://learn.microsoft.com/en-us/dotnet/standard/base-types/best-practices-strings)

## 7.3 논리 데이터 형식

`bool`은 `true` 또는 `false`를 담는다. '제출했는가', '연습 모드인가'처럼 두 가지 상태가 있는 값을 표현. 한 값으로 서로 다른 판단을 섞으면 결과가 달라졌는지 확인하기 어렵다.

```csharp
bool isSubmitted = true;
bool isPractice = false;

Console.WriteLine($"제출 여부 {isSubmitted}");
Console.WriteLine($"연습 모드 {isPractice}");
Console.WriteLine($"일반 모드 {!isPractice}");
```

```text
제출 여부 True
연습 모드 False
일반 모드 True
```

`!`는 불리언 결과를 뒤집는다. 이제 막 생성되어 아직 참·거짓 자체가 결정되지 않은 상태는 `bool?`이나 이유를 구분하는 상태 모델로 표현할 수 있음.

[교재 7.3](https://thebook.io/006890/0109/) · [C# bool](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool)

## 7.4 변하지 않는 값인 상수

`const`는 문자열·문자·불리언 등 C#이 허용하는 타입의 컴파일 시간 상수에도 사용할 수 있음

```csharp
const char PracticeCode = 'P';
const string PracticeLabel = "연습";

char currentMode = 'P';
Console.WriteLine($"{PracticeCode} / {PracticeLabel}");
Console.WriteLine(currentMode == PracticeCode);
```

```text
P / 연습
True
```

[교재 7.4](https://thebook.io/006890/0110/) · [C# const](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/const)

## 7.5 닷넷 데이터 형식

C#의 기본 타입 키워드는 대응하는 .NET 타입의 별칭. 라이브러리 시그니처와 오류 메시지에 두 표기를 만날 수 있음

| C# 키워드 | .NET 형식        |
| --------- | ---------------- |
| `int`     | `System.Int32`   |
| `char`    | `System.Char`    |
| `string`  | `System.String`  |
| `bool`    | `System.Boolean` |
| `object`  | `System.Object`  |

```csharp
System.Int32 total = 50;
int score = total;
Console.WriteLine(score);
Console.WriteLine(typeof(int) == typeof(System.Int32));

Guid playId = Guid.Parse("3a0e73df-aa2a-420a-b2d2-cf66b93562a4");
Console.WriteLine(playId.ToString("D"));
```

```text
50
True
3a0e73df-aa2a-420a-b2d2-cf66b93562a4
```

`Guid`는 .NET이 제공하는 식별자 타입, ID를 코드 안에서 UUID 값으로 다룰 수 있음. 플레이 시각과 UTC 오프셋을 담을 때 `DateTimeOffset`을 사용할 수 있음. 저장소나 API와 교환하는 과정에서 각 형식의 문자열 표현을 정한다. 미리 정한 UUID를 사용했다

[교재 7.5](https://thebook.io/006890/0112/) · [C# 기본 제공 형식](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/built-in-types)

## 7.6 래퍼 형식

래퍼 형식이라고 부르는 예는 `int`에 대응하는 `System.Int32`, `string`에 대응하는 `System.String` 같은 .NET 형식이다. 두 표기를 선언에서 바꿔 써도 같은 타입을 의미. 별칭과 **박싱(boxing)**을 구분해 두면 `object`를 읽을 때 도움이 된다

```csharp
int score = 50;
object boxed = score;
score = 55;

int restored = (int)boxed;
long widened = restored;

Console.WriteLine(boxed.GetType().Name);
Console.WriteLine(restored);
Console.WriteLine(widened);
Console.WriteLine(score);
```

```text
Int32
50
50
55
```

정수를 `object`로 대입하면 정수 값이 박싱. 처음 값 `50`이 저장되어 원본 변수가 바뀌어도 유지. `(int)boxed`는 원래 값 형식으로 꺼내는 언박싱. `long`으로 사용하려면 먼저 원래 타입으로 꺼낸 후 변환. 박싱된 `int`에 `(long)boxed`를 직접 적용하면 `InvalidCastException`이 발생.

[교재 7.6](https://thebook.io/006890/0113/) · [C# 박싱과 언박싱](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/types/boxing-and-unboxing)

## 적용

```csharp
const char PracticeCode = 'P';
string rawName = "  유나  ";
string displayName = rawName.Trim();
bool isSubmitted = true;
int totalScore = 12 + 18 + 20;

Console.WriteLine($"[{PracticeCode}] {displayName}");
Console.WriteLine($"합계 {totalScore}점 / 제출 여부 {isSubmitted}");
```

```text
[P] 유나
합계 50점 / 제출 여부 True
```

## Node.js·NestJS의 C# 차이

- **Node.js / JavaScript** · C#dml `'P'`는 `char`고 `"P"`는 `string`이다. JavaScript에서 두 표기 모두 문자열이다. 이름의 앞뒤 공백을 없앨 때 C#의 `Trim()`에 대응해 `trim()`을 쓰고 반환값을 받는다.

- **NestJS / TypeScript** · `mode: string`으로 받은 값에 허용 코드 검사를 추가. JSON `false`는 불리언, 쿼리`?practice=false`에서 얻은 값은 문자열. 쿼리에 `ParseBoolPipe`를 적용해 불리언으로 변환, 문자열의 truthy 규칙 때문에 연습 모드로 처리되는 상황을 피할 수 있음
