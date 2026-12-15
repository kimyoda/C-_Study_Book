# 01.3. 첫 C# 프로그램 작성

> **.NET 10 LTS C# 14**기준.

## 학습 목표

- `Program.cs`를 수정하고 실행한 결과에서 변경점 확인
- 최상위 문과 명시적인 `Main`으로 작성된 두 코드를 읽는다
- 빌드 오류와 출력 내용의 오류를 구분해서 고친다

## 3.1 Hello World 프로그램

**직접 바꾼 한 줄이 실행되는지** 확인. 터미널의 현재 경로와 편집기에서 연 프로젝트 경로가 같은 지 먼저 본다. 프로젝트를 열었을 때 보이는 `MiniScore.csproj` 옆의 `Program.cs`를 수정

```csharp
Console.WriteLine("미니게임 집계 도구가 시작됐다.");
```

저장하고 프로젝트 폴더에서 실행.

```bash
dotnet run
```

**출력**

```text
미니게임 집계 도구가 시작됐다.
```

| 코드 조각                            | 역할                                      |
| ------------------------------------ | ----------------------------------------- |
| `Console`                            | .NET의 콘솔 입출력 기능을 제공하는 클래스 |
| `.WriteLine`                         | 줄 끝까지 출력하는 메서드를 가리킨다      |
| `("미니게임 집계 도구가 시작됐다.")` | 메서드를 호출하며 표시할 문자열을 건넨다  |
| `;`                                  | 이 호출문이 끝났음을 알린다               |

PHP에서 `echo "..."`로 표시하거나 Node.js에 `console.log(...)`으로 콘솔에 한 줄을 쓰던 것과 출력 목적이 유사하다. C#에서는 `Console`과 `WriteLine`의 대소문자를 API에 맞게 써야 한다

### 두 호출의 실행 순서 확인

```csharp
Console.WriteLine("미니게임 집계");
Console.WriteLine("오늘의 결과를 표시한다.");
```

```text
미니게임 집계
오늘의 결과를 표시한다.
```

위 두 문장은 순서대로 실행. 문장의 순서를 바꾸고 다시 실행하면 출력 순서도 달라짐.

### 빌드한 결과와 실행을 나누어 확인

`dotnet run`만으로 코드 변경을 확인할 수 있음. 프로그램이 어느 단계에서 실패했는 지 읽으려면 다음과 같이 단계별로 실행할 수 있음

```bash
dotnet build
dotnet run --no-build
```

```bash
% dotnet build
복원 완료(0.3초)
  MiniScore net10.0 성공 (0.1초) → bin/Debug/net10.0/MiniScore.dll

성공 빌드(0.7초)
% dotnet run --no-build
미니게임 집계
오늘의 결과를 표시한다.
```

첫 번째 줄이 성공하면 일반적인 Debug 빌드에 `bin/Debug/net10.0/MiniScore.dll`이 생긴다. 두 번째 줄은 앞서 만들어 둔 결과를 사용한다.
**코드를 고친 직후 `--no-build`만** 실행하면 이전 내용이 출력될 수 있어, 수정 내용을 보려면 다시 빌드하거나 `dotnet run`을 사용

## 3.2 C# 기본 구조

### 교재 명시적인 Main 읽기

네임스페잇 ㅡ안에 클래스가 있고, 클래스의 `Main` 메서드가 실행의 시작점. 아래 코드로 `Program.cs` 전체를 바꾼 뒤 실행하면 한 줄이 출력

```csharp
using System;

namespace MiniScore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("미니게임 집계 도구가 시작됐다.");

        }
    }
}
```

```text
% dotnet run
미니게임 집계 도구가 시작됐다.
```

| 구성                              | 방법                                                                                   |
| --------------------------------- | -------------------------------------------------------------------------------------- |
| `using System;`                   | `System.Console`을 짧게 `Console`로 사용할 수 있게 한다                                |
| `namespace MiniScore`             | `Program` 같은 타입 이름을 담는 이름 공간                                              |
| `class Program`                   | 메서드 등 프로글매 구성 요소를 묶는 클래스                                             |
| `static void Main(string[] args)` | 앱의 시작점. `static`은 인스턴스 없이 호출하는 멤버, `void`는 반환값이 없음을 나타낸다 |
| `string[] args`                   | 터미널에 프로그램에 전달하는 인수 배열.                                                |
| `{...}`                           | 선언이나 실행 구문이 어디에 속하는지 드러내는 블록                                     |

### 현재 템플릿 최상위 문과 연결하기

`Console.WriteLine(...)`은 **최상위 문(top-level statement)**이다. 컴파일러가 이를 실행하는 진입점 코드를 생성.
프로젝트에 최상위 문을 포함할 수 있는 파일은 하나. 명시적 `Main`의 모습을 연습할 때 `Program.cs` **전체를 바꾸면**같은 파일에 두 흐름을 섞지 않고 비교할 수 있음

콘솔 템플릿에 `Console`을 쓰는 데 `using System;`이 보이지 않는 것은 프로젝트 **암시적 using** 설정 덕분. `System.Console.WriteLine("집계시작");`처럼 완전한 이름을 쓰면 어떤 네임스페이스에 있는 타입인지 눈에 보인다
[최상위 문](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/program-structure/top-level-statements) · [Main과 명령줄 인수](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/program-structure/main-command-line)
