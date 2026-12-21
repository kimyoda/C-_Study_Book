# 02.19. 함수 사용하기

> **.NET 10 LTS C# 14**기준.

## 학습 목표

- 반복되는 작업을 이름 있는 코드로 묶고 입력과 반환을 명시
- 선택적 인수, 명명된 인수, 오버로드를 호출 코드에 구분
- 재귀의 종료 조건과 로컬 함수의 범위를 추적
- CLI에 전달된 인수를 입력 경계에 검사

## 19.1 함수

같은 계산이나 출력 작업을 여러 곳에서 써야 한다면 하나의 이름으로 묶는다. 호출하는 코드에 이름을 통해 작업의 의도를 알 수 있어야 한다.
C#에서 타입 안에 선언된 함수는 일반적으로 **메서드**, 다른 함수 안에 선언된 함수는 **로컬 함수**라고 부른다

```csharp
static void Main(string[] args)
{
    PrintSectionTitle("접수 집계");
    PrintSectionTitle("결과 검증");
}

static void PrintSectionTitle(string title)
{
    Console.WriteLine($"[{title}]");
}
```

**출력**

```text
[접수 집계]
[결과 검증]
```

머리말의 모양을 바꿀 때 한곳을 수정하면 두 호출에 반영

## 19.2 함수 정의하고 사용

**정의**는 이름, 반환 타입, 매개변수, 본문을 작성하는 일. **호출**은 이름과 괄호를 써서 본문을 실행하는 일. 아래는 클래스에 메서드를 두고 실행 코드를 따로 작성한다

```csharp
static void Main(string[] args)
{
    RunLog.Start();
    RunLog.Finish();
}

static class RunLog
{
    public static void Start()
    {
         Console.WriteLine("시작");
    }

    public static void Finish()
    {
        Console.WriteLine("완료");
    }
}
```

**출력**

```text
시작
완료
```

`시작`, `완료`, `static` 메서드는 위처럼 타입 이름을 부를 수 있음. 선언의 나열 순서가 실행 순서를 정하지 않음. `Start`, `Finish`의 호출 순서를 바꾸면 출력 순서가 바뀐다

## 19.3 매개변수와 반환값

매개변수는 함수 정의 쪽의 이름과 타입. 인수는 호출 순간에 전달하는 구체적인 값. 반환값은 계산 결과를 호출자에게 전달. `void` 메서드는 계산 결과를 값으로 돌려주지 않더라도 출력 등의 동작을 수행할 수 있음

```csharp
int total = CalculateScore(42, 5);
PrintScore(total);

static int CalculateScore(int score, int bonus)
{
    return score + bonus;
}

static void PrintScore(int score)
{
    Console.WriteLine($"최종 점수: {score}");
}
```

**출력**

```text
최종 점수: 47
```

`score`와 `bonus`는 매개변수, `42`와 `5`는 인수다. 계산과 콘솔 출력을 분리하면 계산은 테스트나 API에 호출할 수 있음

## 19.4 매개변수가 있는 함수

입력의 역할을 이름으로 구분, 같은 타입이 여러 개여도 순서가 의미를 바꿀 수 있다는 점을 확인. C# 기본 매개변수 전달은 값 전달. 정수 매개변수를 본문 안에서 바꿔도 호출자가 가진 정수 변수는 그대로

```csharp
int original = 42;
ShowAdjusted(original, 5);
Console.WriteLine($"호출자: {original}");

static void ShowAdjusted(int score, int bonus)
{
    score += bonus;
    Console.WriteLine($"함수 안: {score}");
}
```

**출력**

```text
함수 안: 47
호출자: 42
```

변경된 값을 호출자에게 반영하려면 반환하고 결과를 받아 쓸 수 있다. 참조 형식인 배열을 기본 방식으로 넘기면 참조가 복다쇤다. 같은 배열 원소를 수정하는 일과 매개변수에 새 배열을 대입하는 일은 다르게 관찰

## 19.5 반환값이 있는 함수

`return`은 값을 보내고 함수를 종료한다. 반환형이 `int`인 함수는 정상적으로 끝나는 모든 경로에 `int`로 전달 가능한 값을 돌려준다. 조건에 따라 일찍 반환하면 실패·예외 정책을 처음에 표시할 수 있음

```csharp
Console.WriteLine(CalculateFee(0, 1500));
Console.WriteLine(CalculateFee(3, 1500));

static int CalculateFee(int quantity, int price)
{
   if (quantity <= 0)
   {
        return 0;
    }

    return checked(quantity * price);
}
```

**출력**

```text
0
4500
```

이 함수는 수량이 0 이하일 때 결과를 0으로 해석. 서비스의 계약이 "음수 요청은 오류"라면 그 분기는 유효한 0과 분리해 처리

## 19.6 함수를 사용하여 큰 값과 작은 값, 절댓값 구하기

두 수를 비교해 필요한 값을 선택할 수 있음. 절댓값은 음수면 부호를 뒤집는다. 최솟값의 부호를 바꿀 때 같은 정수 타입의 양수 범위가 부족할 수 있어, 여기서는 `long`으로 넓힌 후 계산

```csharp
Console.WriteLine(Larger(42, 17));
Console.WriteLine(Smaller(42, 17));
Console.WriteLine(Magnitude(-7));
Console.WriteLine(Magnitude(int.MinValue));

static int Larger(int left, int right)
{
     return left >= right ? left : right;
}
static int Smaller(int left, int right)
{
    return left <= right ? left : right;
}

static long Magnitude(int value)
    => value < 0 ? -(long)value : value;
```

**출력**

```text
42
17
7
2147483648
```

비슷한 계산을 할 때 `Math.Max`, `Math.Min`, `Math.Abs` 도 사용할 수 있음. `int.MinValue`의 절댓값을 정확히 얻으려면 `Math.Abs((long)value)`처럼 변환을 먼저 적용

## 19.7 XML 문서 주석을 사용하여 함수 설명 작성

`///`로 붙인 XML 주석은 호출자가 읽는 설명을 적는데 쓰인다. `<summary>`에 역할, `<param>` 에는 각 인수 의미, `<returns>`에 반환 단위나 결과의 의미를 담는다.

```csharp
Console.WriteLine(PriceRules.CalculateMinorUnits(2, 125025));

static class PriceRules
{
   /// <summary>상품의 합계 금액을 최소 화폐 단위로 계산한다.</summary>
   /// <param name="quantity">구매 수량입니다.</param>
   /// <param name="unitPrice">최소 화폐 단위로 저장한 단가이다.</param>
   /// <returns>최소 화폐 단위의 합계입니다.</returns>
        public static long CalculateMinorUnits(int quantity, int unitPrice)
        {
            return checked((long)quantity * unitPrice);
        }
}
```

```text
250050
```

주석은 실행 계산이 관여하지않음. 편집기가 문서 주석을 보여 줄 때 정수 금액의 단위를 호출자가 읽을 수 있음

[교재 19.7](https://thebook.io/006890/0327/) · [Microsoft Learn · XML 문서 주석](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/)

## 19.8 기본 매개변수

선택적 매개변수를 두면 호출자가 인수를 생략할 수 있음. `bonus = 0`은 호출할 때 생략한 보너스 인수에 적용. 필수 인수와 선택적 인수를 선언할 때 위치도 함께 확인

```csharp
Console.WriteLine(Score(42));
Console.WriteLine(Score(42, 5));

static int Score(int baseScore, int bonus = 0)
{
    return baseScore + bonus;
}
```

**출력**

```text
42
47
```

일반적인 정적 호출의 기본값은 호출 측에서 사용되어, 여러 프로젝트가 호출하는 공개 API의 기본값을 변경할 때 호출자가 사용하는 버전도 고려

## 19.9 명명된 매개변수

인수의 의미가 호출문에서 분명한다면 `매개변수이름: 값`으로 전달할 수 있음. 아래 코드는 같은 `int` 두 개의 역할을 드러낸다

```csharp
Console.WriteLine(Remaining(used: 2, total: 5));

static int Remaining(int total, int used)
{
    return total - used;
}
```

**출력**

```text
3
```

이름을 모두 사용했으므로 선언 순서와 다른 위치로 적어도 각각 대응하는 매개변수에 전달. 공개 메서드의 매개변수 이름을 바꾸면 이름으로 호출한 코드에 수정이 필요할 수 있음

[교재 19.9](https://thebook.io/006890/0329/) · [Microsoft Learn · 명명된 인수와 선택적 인수](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/named-and-optional-arguments)

## 19.10 함수 오버로드: 다중 정의

클래스 안에서 같은 이름으로 여러 메서드를 정의할 수 있음. 호출 시 넘긴 인수의 개수와 타입을 보고 적합한 함수를 선택. 반환타입만 다른 메서드를 같은 매개변수로 두면 이 호출 방식으로 구분할 수 없음

```csharp
Console.WriteLine(ScoreText.Format(42));
Console.WriteLine(ScoreText.Format("유나", 42));

static class ScoreText
{
    public static string Format(int score) => $"{score}점";
    public static string Format(string player, int score) => $"{player}: {score}점";
}
```

**출력**

```text
42점
유나: 42점
```

호출자가 정수를 하나만 넘기면 첫 메서드, 이름과 점수를 넘기면 두 번째 메서드를 사용. 변환 후보가 여러 개 있는 복잡한 오버로드는 호출자의 예상과 맞는지도 확인. 같은 이름의 오버로드를 보여 주기 위해 클래스 메서드를 사용

## 19.11 재귀 함수

재귀 함수는 자기 자신을 호출. 종료 조건과 조건에 가까워지는 입력 변화가 있어야한다. 중간 호출은 자신의 계산을 마무리하기 위해 안쪽 호출의 반환값을 기다린다

```csharp
Console.WriteLine(Factorial(4));
Console.WriteLine(PowerOfTwo(2));

static long Factorial(int n)
{
    if (n < 0)
    {
        throw new ArgumentOutOfRangeException(nameof(n));
    }

    if (n <= 1)
    {
        return 1;
    }

        return checked(n * Factorial(n - 1));
}

static long PowerOfTwo(int exponet)
{
    if (exponet < 0)
    {
        throw new ArgumentOutOfRangeException(nameof(exponet));
    }

    if (exponet == 0)
    {
        return 1;
    }

    return checked(2 * PowerOfTwo(exponet - 1));
}
```

**출력**

```text
24
4
```

`Factorial(4)`는 `4 * Factorial(3)`으로 이어짐. `Factorial(1)` 1을 돌려준 뒤 호출이 접히면서 24가 된다. 큰 입력에서 결과 범위와 호출 스택의 깊이를 모두 고려. 같은 팩토리얼을 구하는 `for`는 호출 프레임을 늘리지 않고 누적값을 바꿈
[교재 19.11](https://thebook.io/006890/0333/) · [재귀를 사용한 2의 거듭제곱](https://thebook.io/006890/0335/)

## 19.12 함수 범위: 전역 변수와 지역 변수

메서드 안에 선언한 지역 변수는 해당 블록에 사용. 타입에 선언한 정적 필드는 그 타입의 메서드가 공유하는 상태로 둘 수 있음

```csharp
EventCounter.AddBatch();
EventCounter.AddBatch();
Console.WriteLine(EventCounter.Total());

static class EventCounter
{
    private static int _total;

    public static void AddBatch()
    {
        int batchSize = 3;
        _total += batchSize;
    }

    public static int Total() => _total;
}
```

**출력**

```text
6
```

`batchSize`는 `AddBatch`는 지역 변수이고 호출할 때마다 3으로 시작. `_total`은 호출 사이에 값을 유지. 호출에 상관없이 같은 입력으로 같은 결과가 필요하면 상태를 공유하기 전에 매개변수와 반환만으로 표현할 수 있는지 확인.

## 19.13 화살표 함수: =>

`=>` 는 간결한 식을 표시할 수 있음. 메서드 선언 뒤에 붙으면 식 본문, 변수를 초기화하려고 전달하는 위치에서 람다 식이 될 수 있음. 같은 기호가 쓰이는 자리와 왼쪽 선언을 함께 읽는다

```csharp
Console.WriteLine(AddFive(42));
Func<int, int> addFive = value => value + 5;
Console.WriteLine(addFive(42));

static int AddFive(int value) => value + 5;
```

**출력**

```text
47
47
```

`47` 두 줄. 위의 `AddFive`는 이름이 있는 로컬 함수. `value => value + 5` 함수 동작을 `addFive` 변수에 저장하는 람다 식. 대리자와 람다의 상세 내용은 추후 다룬다.

## 19.14 식 본문 메서드

반환할 식 하나로 역할이 선명하면 메서드 본문을 `=> 식;`으로 적을 수 있음. `void` 메서드에 호출식 하나를 두는 형태를 사용할 수 있음

```csharp
Label.Print(42);
Console.WriteLine(Label.FormatWithUnit(42));

static class Label
{
    public static string FormatWithUnit(int score) => $"{score}점";
    public static void Print(int score) => Console.WriteLine(FormatWithUnit(score));
}
```

**출력**

```text
42
42
```

두 줄. 검증, 기록, 계산의 여러 단계를 한 메서드에서 수행하면 중괄호가 있는 블록 본문이 흐름을 보여주기 쉽다.

## 19.15 로컬 함수

큰 메서드 안에서만 의미 있는 보조 로직은 로컬 함수로 둘 수 있음. 캡처가 허용되는 로컬 함수는 바깥 범위의 변수를 읽을 수 있음. `static` 로컬 함수는 지역 상태를 캡처하지 않는 계약을 표현

```csharp
int threshold = 40;
Console.WriteLine(IsPassing(42));
Console.WriteLine(IsPassing(35));
Console.WriteLine(ApplyBonus(42, 5));
bool IsPassing(int score) => score >= threshold;

static int ApplyBonus(int score, int bonus) => score + bonus;
```

**출력**

```text
True
False
47
```

`True`, `False`, `47`이 한 줄씩 나온다
첫 로컬 함수는 바깥의 `threshold`를 사용. 두 번째는 값이 매개변수로만 들어오므로 호출 위치가 달라져도 전달한 두 값을 보고 계산을 이해할 수 있음.

[교재 19.15](https://thebook.io/006890/0339/) · [Microsoft Learn · 로컬 함수](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/local-functions)

## 19.16 Main 메서드의 명령줄 인수

`string[] args`에 앱이 전달받은 인수가 들어간다. 실행 파일 이름과 따옴표가 값이 자동으로 포함되는 구조는 아니므로, 공백이 있는 이름은 셀에서 한 인수로 묶어 전달. 인덱스로 읽기 전에 개수를 확인

```csharp
internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length != 2 || !int.TryParse(args[1], out int score))
        {
            Console.WriteLine("사용법: 이름 점수");
            return 2;
        }

        Console.WriteLine($"{args[0]}: {score}점");
        return 0;
    }
}
```

```sh
dotnet run -- "테스트 유저" 42
dotnet run -- "테스트 유저" abc
```

| 전달 값             | 예상                            | 종료 코드 |
| ------------------- | ------------------------------- | --------- |
| `"테스트 유저" 42`  | `테스트 유저: 42점`             | 0         |
| `"테스트 유저" abc` | 표준 오류에 `사용법: 이름 점수` | 2         |
| 인수 없음           | 동일한 사용법 안내              | 2         |

예제로 실행하려면 `Program.cs`를 이 블록으로 교체해 명시적 `Main`을 사용. 기존 최상위 문과 같은 프로젝트에 두 형태를 함께 붙이지 않음.

[교재 19.16](https://thebook.io/006890/0341/) · [숫자 인수 예제](https://thebook.io/006890/0348/) · [Microsoft Learn · Main 및 명령줄 인수](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/program-structure/main-command-line)
