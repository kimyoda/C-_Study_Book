# 01.4. C# 기본 문법 이해하기

> **.NET 10 LTS C# 14**기준.

## 학습 목표

- `Write`와 `WriteLine`으로 콘솔 출력의 위치와 줄바꿈을 제어
- 주석, 들여쓰기, 토큰 사이 공백이 맡은 일을 구분
- 따옴표·역슬래시·줄바꿈을 문자열에 표현
- 번호 자리 표시자와 문자열 보간의 결과를 비교

## 4.1 출력문

`Console.Write`는 호출이 끝날 때 줄을 바꾸지 않음. `Console.WriteLine`은 출력한 뒤 다음 줄로 이동. 따라서 두 메서드를 섞을 때는 다음 값이 화면의 어느 위치에 이어질지 생각해 볼 수 있음

```csharp
Console.Write("모드: ");
Console.WriteLine("연습");
Console.WriteLine();
Console.Write("결과: ");
Console.WriteLine(50);
```

**예상 출력**

```text
모드: 연습

결과: 50
```

첫 줄은 두 번의 호출을 합친 결과. 인수 없이 호출한 `WriteLine()`은 빈 줄 하나를 만들었다. 디버그할 때 출력 호출과 출력 줄의 수가 항상 같은지부터 확인할 수 있음

`Console.WriteLine(50);`과 `Console.WriteLine("50");`은 둘 다 `50`을 표시. 이때 하나는 정술, 다른 하나는 문자열을 전달한다.

[교재 4.1](https://thebook.io/006890/0048/) · [Console.Write](https://learn.microsoft.com/en-us/dotnet/api/system.console.write) · [Console.WriteLine](https://learn.microsoft.com/en-us/dotnet/api/system.console.writeline)

## 4.2 주석문 (코드 설명문)

주석은 읽는 사람에게 코드를 설명한다. `//`는 그 줄의 끝까지, `/* ... */`는 시작 기호부터 끝 기호까지 주석이다. 여러 줄 주석은 중첩할 수 없음. 문자열 안의 `//`는 텍스트로 취급되므로 주석을 시작하지 않음

```csharp
// 연습 모드에서도 일반 모드와 같은 제목을 사용한다
Console.WriteLine("미니게임 결과");

/*
 * 화면을 볼 때 플레이 모드도 구분할 수 있또록
 * 제목 다음 줄에 모드 이름을 표시한다.
 */
Console.WriteLine("연습 모드");
Console.WriteLine("https://example.com/mini");
```

```text
미니게임 결과
연습 모드
https://example.com/mini
```

`///`는 타입이나 메서드 선언에 붙여 문서화할 때 사용한다. 예로 기존 프로젝트 메서드 바로 위에 `/// <summary>집계 결과의 제목을 표시한다</summary>`를 볼 수 있음. 에디터에서 호출부의 설명으로 확인할 수 있음.

좋은 주석은 `Console.WriteLine`을 **왜**그 제목이나 표시 규칙을 선택했는지를 남긴다. 코드의 규칙을 바꾸면 같은 규칙을 설명하는 주석도 함께 수정한다.
[C# XML 문서 주석](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/)

## 4.3 들여쓰기

들여쓰기는 코드의 소속을 눈으로 보여 준다. 추후 `class`와 `Main`에 어떤 문장이 각 블록에 속하는지 중괄호로 정해진다. 안쪽 블록으로 들어갈 때는 한 단계 들여쓰는 식으로 맞춘다. .NET 코드 스타일에 따라 **공백 4칸**을 사용

```csharp
using System;

internal class Program
{
    static void Main()
    {
        Console.WriteLine("집계 화면");
        Console.WriteLine("집계 완료");
    }
}
```

```text
집계 화면
집계 완료
```

두 출력 호출을 왼쪽으로 옮겨도 `Main`의 중괄호 안에 있으면 실행 순서가 유지. 반면 닫는 중괄호를 앞으로 옮기면 소속이 달라지고 컴파일 오류가 생길 수 있음. **중괄호로 범위를 표현한 뒤 들여쓰기로 표시**하면 조건 블록도 같은 방식으로 읽을 수 있음

[교재 4.3](https://thebook.io/006890/0054/) · [.NET C# 코딩 규칙](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)

## 4.4 공백 처리

공백이 어디에 있느냐에 따라 의미가 달라짐. 코드의 토큰을 구분하는 공백과 문자열 안에 저장되는 공백을 나누어 읽는다

| 예                           | 공백                                                                                            |
| ---------------------------- | ----------------------------------------------------------------------------------------------- |
| `class Program`              | `class` 키워드와 `Program` 이름을 구분. `classProgram` 으로 ㅂ투이면 별개의 이름 한 개로 읽힌다 |
| `Console.WriteLine("완료");` | 괄호와 문자열 주변의 여백이다. `Console.WriteLine("완료");`와 같은 호출                         |
| `"미니게임 결과"`            | 문자열에 들어 있는 두 공백이 그대로 출력                                                        |

```csharp
Console.WriteLine( "미니게임 결과" );
Console.WriteLine("미니게임 결과");
```

두 번째 줄만 단어 사이에 공백이 두 칸 들어 있다.

```text
미니게임 결과
미니게임  결과
```

일반적인 문장에서 줄바꿈만으로 호출문이 끝나지 않음. 3장의 출력 호출처럼 필요한 위치에 `;`를 쓴다. 이후 여러 줄로 이어 쓰는 표현식이나 읽기 좋은 호출문을 만나도, 컴파일러가 읽는 경계는 문법을 기준으로 확인

## 4.5 이스케이프 시퀀스

일반 문자열 `"..."` 안에서 역슬래시는 특별한 표기를 시작한다. 에를 들어 `\n` 두 글자를 소스에 적으면 실제 값에 LF 줄바꿈 문자 한 개가 들어간다. 실제 역슬래시를 넣으면 `\\`를 쓴다

| 표기 | 문자열 값           |
| ---- | ------------------- |
| `\n` | 줄바꿈 문자 LF      |
| `\r` | 캐리지 리턴 문자 CR |
| `\t` | 탭 문자             |
| `\"` | 큰따옴표 한 개      |
| `\\` | 역슬래시 한 개      |

```csharp
Console.WriteLine("모드: \"연습\"\n상태: 완료");
Console.WriteLine("C:\\reports\\score.txt");
```

```text
모드: "연습"
상태: 완료
C:\reports\score.txt
```

`WriteLine` 자체도 끝에 줄바꿈을 추가한다. 문자열 중간에 들어간 `\n`은 그 내부에 줄을 바꾼다. 운영체제 일반 개행 규칙이 필요한 경우 `Environment.NewLine`을 사용할 수 있음

### 경로를 세 가지 문자열 문법으로 표현

```csharp
Console.WriteLine("C:\\reports\\score.txt");
Console.WriteLine(@"C:\reports\score.txt");
Console.WriteLine("""C:\reports\score.txt""");
```

```text
C:\reports\score.txt
C:\reports\score.txt
C:\reports\score.txt
```

일반 문자열 `\\`는 한 글자가 된다. 축자 문자열 `@"..."`은 역슬래시를 그대로 보존, 문자열 안에 큰따옴표를 넣을 때는 `""`처럼 두 개 쓴다. C# 11에서 추가된 원시 문자열 큰따옴표 구분자 `""`도 내부의 역슬래시를 그대로 보존한다. 여기서 경로를 **표시**하는 동작만 하므로 실행 환경에 해당 파일이 없어도 된다.
[교재 4.5](https://thebook.io/006890/0058/) · [C# 문자열 리터럴](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/strings/)

## 4.6 자리 표시자

번호 자리 표시자 `{0}`, `{1}`는 서식 문자열 뒤에 전달한 값의 순서에 대응. **첫 번째 값이 0번**이다. 같은 값을 두 번 쓰거나, 번호를 바꿔 표시 순서를 바꿀 수 있음

```csharp
Console.WriteLine("모드: {0}, 합계: {1점}", "연습", 50);
COnsole.WriteLine("{1}점 / {0} / 다시 {1}점", "연습", 50);
```

```text
모드: 연습, 합계: 50점
50점 / 연습 / 다시 50점
```

서식 적용을 위해 값도 넘긴 호출에 존재하지 않는 번호를 사용하면 실행 중 `FormatException`이 발생할 수 있음. 기존 코드의 출력이 다르면 **전달한 값의 개수와 번호**부터 확인

### 번호 뒤에 정렬 폭과 서식 붙이기

```csharp
Console.WriteLine("[{0, 5}] / {1:D3}", 50, 7);
Console.WriteLine("[{0, -5}] / {1:D3}", 50, 7);
```

```text
[   50] / 007
[50   ] / 007
```

`{0, 5}`는 첫 값을 폭 5칸에 오른쪽으로 `{0, -5}`는 왼쪽으로 맞춘다. `{1:D3}`은 두 번째 정수를 최소 세 자리로 표시. `007`을 읽을 때 원래 계산 값은 여전히 정수 `7`이다. 지역 설정에 영향을 받는 화폐나 소수점 서식은 이후 출력 요구사항에 맞춰 적용

### 문자열 보간으로 값의 위치 얻기

문자열 앞에 `$`를 붙이면 중괄호 안에 값을 만드는 식을 넣을 수 있음. JavaScript 템플릿 리터럴에 익숙하면 값이 들어갈 곳에서 바로 식을 읽는 방식이 비슷

```csharp
Console.WriteLine("샷 {0:D2} / 합계 {1}점", 1, 50);
Console.WriteLine($"샷 {1:D2} / 합계 {50}점");
```

```text
샷 01 / 합계 50점
샷 01 / 합계 50점
```

첫 호출의 `{0:D2}`에서 `0`은 서식 뒤에 전달한 첫 값의 **번호**다. 두 번째 호출의 `{1:D2}`에서 `1`은 **표시할 값**이다. 2부 5장에서 점수에 이름을 붙이면 `{totalScore}`처럼 중괄호 안에 변수 이름을 넣을 수 있음.

[교재 4.6](https://thebook.io/006890/0060/) · [.NET 복합 서식 지정](https://learn.microsoft.com/en-us/dotnet/standard/base-types/composite-formatting) · [C# 문자열 보간](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/tokens/interpolated)

## 실습부분

```csharp
// 결과를 확인하는 사람이 플레이 모드를 바로 식별할 수 있게 맨 위에 표시
Console.WriteLine("미니게임 결과");
Console.WriteLine("모드: \"연습\"");
Console.WriteLine("샷 점수: {0} / {1} / {2}", 12, 18, 20);
Console.WriteLine("합계: {0}점", 12 + 18 + 20);
```

```text
미니게임 결과
모드: "연습"
샷 점수: 12 / 18 / 20
합계: 50점
```

이 코드에서 셋째 샷 점수 `20`을 `25`로 정정하려면 **표시하는 줄과 계산하는 줄**에서 각각 변경해야 한다. 한쪽만 바꿔 보고 출력과 합계가 어떻게 어긋나는지 살펴본다.
