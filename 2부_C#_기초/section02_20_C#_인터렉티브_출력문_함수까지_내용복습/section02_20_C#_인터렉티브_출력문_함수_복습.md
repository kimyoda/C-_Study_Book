# 02.20. C# 인터렉티브로 출력문부터 함수까지 내용 복습

> **.NET 10 LTS C# 14**기준.

## 학습 목표

- 대화형 창에서 한 식과 여러 문장을 검증
- 이전에 제출한 변수와 함수가 현재 세션에 어떻게 남는지 확인
- 대화형 검증을 편집기에서 다시 실행할 수 있는 콘솔 코드로 옮김

## 20.1 C# 인터렉티브

VS의 C# 대화형 창은 입력한 C# 코드를 평가하고 결과를 보여주는 REPL 환경. 창이 제겅되는 설치 환경에서 **보기 -> 다른 창 -> C# Interactive**또는 IDE 검색에 열 수 있음. 첫 실습은 창에 한 줄씩 입력.

| 작업           | 입력 혹은 조작          | 동작                                                                           |
| -------------- | ----------------------- | ------------------------------------------------------------------------------ |
| 도움말         | `#help`                 | 사용 가능한 대화형 지시문 확인                                                 |
| 화면 정리      | `#cls` 또는 `#clear`    | 화면을 지운 뒤 같은 변수와 참조를 계속 사용                                    |
| 세션 초기화    | `#reset`                | 초기 상태에 이름·식의 의존 순서를 다시 확인                                    |
| 외부 코드 참조 | `#r` 지시문에 참조 지정 | 현재 세션 참조 추가. 프로젝트 참조나 패지키 등록은 콘솔 프로젝트에 별도로 구성 |

[교재 20.1](https://thebook.io/006890/0351/) · [화면 정리](https://thebook.io/006890/0354/) · [DLL 참조](https://thebook.io/006890/0362/) · [Roslyn · 대화형 창](https://github.com/dotnet/roslyn/blob/main/docs/wiki/Interactive-Window.md)

### 표현식과 저장한 값과 비교

```csharp
int baseScore = 42;
int bonus = 5;
Console.WriteLine(baseScore + bonus);
bonus = 10;
Console.WriteLine(baseScore + bonus);
```

**출력**

```text
47
52
```

첫 번째 계산식은 `47`, 두 번째 계산식은 `52`다. 각각 한 줄씩 입력. 세션을 초기화하면 `baseScore` 등 앞에서 제출한 이름을 다시 선언

### 제어문, 배열, 메서드를 차례로 살펴보기

출력 -> 변수와 연산 -> 제어문 -> 배열 -> 함수 흐름. 아래 배열과 합계 변수의 선언, `foreeach` 블록, 출력문을 순서대로 제출.

```csharp
int[] scores = { 42, 17, 35};
int total = 0;
foreach (int score in scores)
{
    if (score >= 30)
    {
        total += score;
    }
}
Console.WriteLine(total);
```

**출력**

```text
77
```

`77`, `42`, `35`만 기준을 통과. 다음에 조건을 이름 있는 메서드로 옮김. 현재 세션에 예제 선언이 이미 남아 있으면, 세션을 초기화하거나 다른 이름을 사용해 입력을 구분

```csharp
bool IsPassing(int score) => score >= 30;
Console.WriteLine(IsPassing(42));
Console.WriteLine(IsPassing(17));
```

**출력**

```text
True
False
```

`true`, `false` 표시 모양은 대화형 창의 호스트에 따라 차이가 있을수 있음.

[교재의 제어문 실습](https://thebook.io/006890/0359/) · [배열 실습](https://thebook.io/006890/0360/) · [함수 실습](https://thebook.io/006890/0361/)

### .NET 10에서 파일 기반 실습으로 옮기기

대화형 창에서 앞에서 선언한 변수에 의존할 수 있음. 다시 실행하고 공유하려면 필요한 선언을 파일 안에 모아 두면 편하다. 아래는 대화형 실습과 동일한 규칙을 한 번에 실행하는 파일

**Review.cs**

```csharp
static void Main(string[] args)
{

    /* 제어문, 배열, 메서드 */
    int[] scores = { 42, 17, 35};
    int total = 0;
    foreach (int score in scores)
    {
        if (IsPassing(score))
        {
            total += score;
        }
    }
    Console.WriteLine($"통과 점수 합계: {total}");
}
    static bool IsPassing(int score) => score >= 30;
```

.NET 10 SDK가 있는 환경에 작업 폴더에 저장하고 실행

```sh
dotnet run
```

**예상 출력**: `통과 점수 합계: 77`
[Microsoft Learn · .NET 파일 기반 앱](https://learn.microsoft.com/en-us/dotnet/core/sdk/file-based-apps)
