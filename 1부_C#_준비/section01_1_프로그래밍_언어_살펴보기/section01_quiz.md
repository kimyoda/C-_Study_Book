# 01 C# Quiz

## 문제

### 01. C# 프로그래밍 언어 이해

**1. 일반적인 .NET JIT 실행 방식에 C# 코드가 실행되기까지 어떤 과정이 일어나는지?**

- A. 런타임이 `.cs` 파일을 한 줄씩 읽으면서 문법과 타입을 검사
- B. C# 컴파일러가 소스를 IL로 변환, 실행 중 JIT가 필요한 IL을 기계어로 변환
- C. JIT가 `.cs` 파일을 IL로 변환, C# 컴파일러가 프로그램을 실행
- D. C# 컴파일러가 빌드할 때 항상 현재 CPU용 기계어를 만든다

<details>
<summary>정답과 해설</summary>

**정답 B**

- A. `.cs` 소스의 문법과 타입은 C# 컴파일러가 빌드할 때 검사한다.
- B. 빌드에서 IL을 만들고, 실행 단계에 JIT가 필요한 IL을 기계어로 바꾼다
- C. 두 컴파일러의 역할이 뒤바뀌었다. C# 컴파일러가 IL을 만들고 JIT가 그 IL을 받는다.
- D. 문제에 가정한 JIT 방식에 실행 중에 기계어를 생성한다.

</details>

### 2. `Console.WriteLine(50)`과 `Console.WriteLine("50")`은 둘 다 화면에 50을 표시한다. 전달한 값의 타입은 무엇인지

- A. 화면에 같은 값이 보이므로 둘 다 `int`다.
- B. 콘솔에 글자로 표시되므로 둘 다 `string`이다.
- C. `"50"`을 `int`가 필요한 곳에 넘기면 자동으로 정수로 변환된다.
- D. `50`은 `int`이고 `"50"`은 `string`이다

<details>
<summary>정답과 해설</summary>

**정답 D**

- A. 출력 모양이 같아도 큰따옴표로 감싼 `"50"`은 묹자열.
- B. `WriteLine`은 정수도 받아서 글자로 표시할 수 있음. 전달한 `50`의 타입은 `int`이다.
- C. 문자열을 정수로 쓰려면 `int.Parse("50")`처럼 명시적으로 변환해야 한다.
- D. C#에서 여기의 `50`은 정수 리터럴이고, `"50"`은 문자열 리터럴.

</details>

### 3. `dotnet` 명령은 실행되나 `dotnet --list-sdks`에 아무것도 나오지 않는다. 새 콘솔 프로젝트를 만들고 빌드하려면 무엇을 확인해야 하는지?

- A. .NET SDK가 설치되어 있고 터미널에 인식되는지 확인.
- B. .NET 런타임만 설치하면 프로젝트를 만들고 빌드할 수 있음.
- C. VS Code에 C# Dev Kit만 설치하면 프로젝트를 빌드할 수 있음.
- D. `dotnet --version`이 설치된 모든 SDK를 보여 주어 `--list-sdks` 결과는 무시한다.

<details>
<summary>정답과 해설</summary>

**정답 A**

- A. 프로젝트 생성과 빌드에 SDK가 필요. `--list-sdks`는 dotnet이 인식한 SDK 목록을 보여준다.
- B. 런타임은 이미 빌드된 앱을 실행하는 데 쓰인다. 프로젝트 생성과 빌드 도구는 SDK에 들어있음.
- C. C# Dev Kit은 편집기에 프로젝트 작업을 돕는 확장이다. 실제 빌드에는 .NET SDK가 필요
- D.`--version`은 현재 폴더에 선택된 SDK 버전을 보여준다. 전체 목록을 보는 명령은 `--list-sdks`이다.

</details>

### 4. MiniScore 프로젝트가 대상으로 하는 .NET 버전인 `net10.0`을 확인하거나 변경하려면 어디를 열어야 하나?

- A. `Program.cs`
- B. `bin/` 폴더
- C. `MiniScore.csproj`
- D. `obj/` 폴더

<details>
<summary>정답과 해설</summary>

**정답 C**

- A. `Program.cs`에 실행할 C# 소스 코드가 들어있다.
- B. `bin/`에 빌드가 끝난 뒤 실행에 사용하는 파일이 생성된다.
- C. 프로젝트 설정 파일인 `MiniScore.csproj`의 `<TargetFramework>net10.0</TargetFramework>`에서 지정해요.
- d. `obj/`에 패키지 복원과 빌드 과정에 사용하는 중간 파일이 생성된다.

</details>

### 5. 이전 결과를 출력하는 코드를 `dotnet build`를 빌드했다. 그 뒤 `Program.cs`를 새 결과가 출력되도록 수정하고 저장했다. 같은 폴더에 추가 빌드 없이 `dotnet run --no-build`를 실행하면 무엇이 출력되는 지?

- A. 새 결과
- B. 이전 결과와 새 결과가 차례로 출력된다
- C. 소스가 수정됐으므로 실행 오류가 발생한다
- D. 이전 결과

<details>
<summary>정답과 해설</summary>

**정답 D**

- A. 새 결과를 보려면 수정한 소스로 다시 빌드해야 한다. `dotnet run`을 실행하면 빌드와 실행을 함께 할 수 있음
- B. `--no-build`는 이미 만들어 둔 빌드 결과만 실행한다. 수정한 소스가 따로 실행되지 않으므로 새 결과는 나오지 않는다.
- C. 기존 빌드 결과가 있으므로 소스 파일을 수정한 뒤에도 그 결과를 실행할 수 있음
- D. `--no-build`가 빌드를 건너뛰어 이전에 만들어 둔 빌드 결과에 이전 결과가 출력됀다.

</details>

### 6. 새 콘솔 프로젝트의 `Program.cs`에 `Console.WriteLine("시작");` 한 줄만 있습니다. 소스에 `Main`이 보이지 않아도 실행되는 이유는 무엇인지?

- A. 컴파일러가 최상위 문을 실행할 진입점 코드를 생성
- B. 편집기가 실행 직전에 `Program.cs`에 `Main`을 써 넣는다
- C. .NET 런타임이 `.cs` 파일을 읽어 첫 번째 줄을 실행
- D. `Console.WriteLine` 메서드가 프로그램 진입점.

<details>
<summary>정답과 해설</summary>

**정답 A**

- A. `Console.WriteLine("시작");`은 최상위 문이다. C# 컴파일러가 이 문장을 실행할 진입점을 만들어준다. (`using System;`이 없어도 `Console`을 쓸 수 있는 것은 새 프로젝트 템플릿 암시적 using 설정 덕분)
- B. 진입점은 컴파일 과정에서 생성. `Program.cs`는 한 줄인 상태로 둘 수 있다.
- C. 런타임은 빌드된 어셈블리의 진입점을 실행
- D. `Console.WriteLine`은 진입점에 호출되는 출력 메서드다.

</details>

### 7. 다음 코드의 출력은 어떻게 배치될 지

```chsarp
Console.Write("모드 ");
Console.WriteLine("연습");
Console.WriteLine();
Console.WriteLine("합계 50");
```

- A. 첫 줄에 `모드 연습`, 바로 다음 줄에 `합계 50`
- B. `모드`, `연습`, 빈 줄, `합계 50` 순서로 각각 한 줄
- C. `모드 연습`, 빈 줄, `합계 50` 순서로 각각 한 줄
- D. `모드 연습합계 50`이 한 줄에 출력된다.

<details>
<summary>정답과 해설</summary>

**정답 C**

- A. 인수 없이 호출한 `Console.WriteLine()`이 빈 줄을 한 줄 추가한다.
- B. 첫 호출은 `Write`이므로 `모드`를 출력한 뒤 같은줄에 `연습`이 이어진다.
- C. `Write`와 첫 `WriteLine`이 `모드 연습`을 한 줄로 만들고, 다음 `WriteLine()`이 빈 줄을 만든 뒤 마지막 호출이 `합계 50`을 출력한다.
- D. `Console.WriteLine("연습")`에서 첫 출이 끝난다.

</details>

### 8. 다음은 `Program` 클래스 안에 있는 `Main` 메서드다. 실행 결과는 무엇인지

```csharp
static void Main()
{
    Console.WriteLine("A // B" ); /* 메모 */
}
```

- A. `A // B`가 출력된다. `A`와 `//` 사이에 공백이 두칸.
- B. `Console.WriteLine` 앞에 들여쓰기가 없어 컴파일 오류가 발생.
- C. `//`부터 주석으로 처리돼 `A`까지만 출력.
- D. 공백이 자동으로 정리돼 `A // B`가 출력. `A`와 `//` 사이에 공백이 한칸.

<details>
<summary>정답과 해설</summary>

**정답 A**

- A. 따옴표 안의 공백과 `//`는 문자열에 포함. 호출문 뒤의 `/* 메모 */`는 블록 주석으로 처리.
- B. 이 코드에 `Main` 본문 범위는 `{}`로 정해진다. 들여쓰기는 그 범위를 읽기 쉽게 보여준다.
- C. `//`가 큰따옴표 안에 있어 그대로 출력된다.
- D. 괄호 안에 문자열 바깥에 둔 공백은 출력에 영향을 주지 않으나, 문자열 안의 공백 두 칸은 그대로 유지.

</details>

### 9. 두 문자열 리터럴을 각각 출력했을 때 결과가 같은 보기는 무엇인지

- A. `"C:\\reports\\score.txt"`와 `@"C:\\reports\\score.txt"`
- B. `"C:\reports\score.txt"`와 `@"C:\reports\score.txt"`
- C. `@"A\nB"`와 `"A\nB"`
- D. `"C:\\reports\\score.txt"`와 `@"C:\reports\score.txt"`

<details>
<summary>정답과 해설</summary>

**정답 D**

- A. 일반 문자열의 `\\`는 역슬래시 한 개가 되고, `@"..."` 축자 문자열의 `\\`는 역슬래시 두 개로 유지된다. 첫 번째는 `C:\reports\score.txt`, 두번째는 `C:\\reports\\score.txt`가 출력.
- B. 일반 문자열 `"C:\reports\score.txt"`에 `\r`은 캐리지 리턴이라 유효하나 `\s`는 유효한 이스케이프가 아니어서 컴파일 오류가 생긴다.
- C. 축자 문자열은 `\n`를 글자 두 개로 그대로 표시. 일반 문자열은 `\n`을 줄바꿈으로 처리.
- D. 일반 문자열에서 `\\`로 적은 역슬래시와 축자 문자열에 `\`로 적은 역슬래시가 각각 한 개로 표시, 둘 다 `C:\reports\score.txt`를 출력.

</details>

### 10. `50점 / 연습 / 다시 50점`을 정확히 출력하는 코드는 무엇인지

- A. `Console.WriteLine("{1점} / {0} / 다시 {1점}", "연습", 50);`
- B. `Console.WriteLine("{1}점 / {0} / 다시 {1}점", "연습", 50);`
- C. `Console.WriteLine("{0}점 / {1} / 다시 {0}점", "연습", 50);`
- D. `Console.WriteLine($"{50:D3}점 / 연습 / 다시 {50:D3}점");`

<details>
<summary>정답과 해설</summary>

**정답 B**

- A. `{1점}`은 잘못된 자리 표시자예요. 중괄호 안에는 인덱스 숫자가 와야 해요. 컴파일 오류가 아니라 실행 중 서식 문자열을 해석할 때 `FormatException`이 발생해요.
- B. `{0}`은 첫 번째 값인 `"연습"`, `{1}`은 두 번째 값인 `50`을 가져와요. `{1}`을 두 번 써서 50을 반복하고, `점`은 중괄호 뒤에 붙여요.
- C. 자리 표시자 번호가 바뀌어서 `연습점 / 50 / 다시 연습점`이 출력돼요.
- D. 문자열 보간에서 `D3`는 정수를 최소 세 자리로 표시해요. 그래서 `050점 / 연습 / 다시 050점`이 출력돼요.

</details>
