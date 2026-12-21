# 02.5. 변수 만들기

> **.NET 10 LTS C# 14**기준.

## 학습 목표

- 변수 선언에 타입, 이름, 초기값을 읽는다
- 리터럴, 변수 이름, 값을 만드는 식을 구분한다
- 선언·초기화·재할당이 언제 일어나고 게산 결과에 어떻게 반영되는지 확인
- 프로그램 실행 중 바뀌는 값과 컴파일 시간에 정하는 상수를 구분

## 5.1 변수

**변수**는 프로그램이 사용하거나 수정할 값을 이름으로 참조할 수 있게 한다

```csharp
int thirdShot = 20;
Console.WriteLine($"정정 전 셋째 샷 {thirdShot}점");

thirdShot = 25;
Console.WriteLine($"정정 후 셋째 샷 {thirdShot}점");
```

**예상 출력**

```text
정정 전 셋째 샷 20점
정정 후 셋째 샷 25점
```

| 코드              | 읽는 법                                     |
| ----------------- | ------------------------------------------- |
| `int`             | 정수를 담도록 정해진 타입.                  |
| `thirdShot`       | 변수를 찾아 읽거나 갱신하는 이름            |
| `= 20`            | 선언할 때 초기값을 준다                     |
| `thirdShot = 25;` | 이미 선언한 변수에 같은 타입의 새 값을 저장 |

지역 변수 이름은 `thirdShot`처럼 카멜 표기법을 흔히 사용한다. 대소문자를 구분하므로 `ThirdShot`은 별개의 이름. 이름의 첫 글자는 문자나 밑줄을 쓰고, 숫자는 뒤에 붙일 수 있음. 명령줄에서 `CS0103`이 나오면 해당 이름이 현재 범위에 선언됐는 지, 철자와 대소문자가 일치하는지부터 본다. TypeScript와 확인 시점이 비슷하다.

[교재 5.1](https://thebook.io/006890/0066/) · [C# 식별자 이름 규칙](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/identifier-names)

## 5.2 리터럴 사용

**리터럴**은 코드에 직접 적어 값을 표현하는 표기. `12`와 `18`은 정수 리터럴, `firstShot`은 변수의 이름. `firstShot + 18`은 변수를 읽어 새 값을 만드는 식

| 표기     | 의미                                       |
| -------- | ------------------------------------------ |
| `12`     | 정수 12                                    |
| `1_000`  | 읽기 편하게 자릿수 구분자를 넣은 정수 1000 |
| `"연습"` | 문자열 연습                                |
| `'P'`    | 문자 P 한 코드 단위                        |
| `true`   | 논리값 참                                  |

```csharp
int initialScore = 12;
int runningTotal = initialScore + 18;
string mode = "연습";

Console.WriteLine($"{mode} 합계 {runningTotal}점");
Console.WriteLine(1_000);
```

```text
연습 합계 30점
1000
```

API 응답에서 `"12"`처럼 문자열로 받은 값을 정수 변수에 저장하려면 먼저 숫자로 해석.

## 5.3 변수를 만들어 값 저장 후 사용

선언과 첫 대입을 두 문장으로 나눌 수 있음. C# 컴파일러는 **지역 변수를 읽는 시점에 값이 확실히 대입했는지** 확인. 아래에 대입문을 생략 `Console.WriteLine(totalScore);`를 실행하려 하면 빌드 단계에서 초기화되지 않은 지역 변수 오류가 생김

```csharp
int totalScore; // 선언
totalScore = 30; // 첫 대입
Console.WriteLine(totalScore);

int previousTotal = totalScore; // 이 시점의 정수 값을 복사
totalScore = 50;

Console.WriteLine($"이전 {previousTotal}점 / 지금 {totalScore}점");
```

```text
30
이전 30점 / 지금 50점
```

`previousTotal`은 대입한 시점의 값을 보관. `totalScore`를 나중에 바꿔도 앞서 복사한 정수는 그대로. 따라서 점수 조정 전후를 함께 기록할 수 있음. 대입을 통해 저장한 계산값도 원본 점수가 바뀔 때 다시 계산해야 한다

[교재 5.3](https://thebook.io/006890/0072/) · [C# 지역 변수 선언](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/declarations)

## 5.4 변수 선언과 동시에 초기화하기

만드는 시점에 값을 알고 있으면 선언과 초기화를 한 문장에 적을 수 있음. 초기화의 오른쪽에 리터럴이나 이미 저장한 다른 변수, 계산식이 들어갈 수 있음.

```csharp
int firstShot = 12;
int secondShot = 18;
int subtotal = firstShot + secondShot;

secondShot = 20;
Console.WriteLine(subtotal);

subtotal = firstShot + secondShot;
Console.WriteLine(subtotal);
```

```text
30
32
```

첫 출력은 이전에 저장한 합계. 둘째 출력에 정정된 둘째 샷 점수로 합계를다시 계산. 점수 정정 후 결과를 제공하는 코드면 **새 점수를 저장하는 시점과 합계를 읽는 시점**을 함께 확인

## 5.5 형식이 같은 변수 여러 개를 한 번에 선언하기

같은 타입의 지역 변수는 쉼표로 이어 선언할 수 있음. 쉼표로 나눈 각 이름은 별도로 초기화한다

```csharp
int normalScore = 30, practiceScore = 50;
Console.WriteLine($"{normalScore} / {practiceScore}");
```

```text
30 / 50
```

`int normalScore, practiceScore = 50;` 이라면 `practiceScore`만 초기화. `normalScore`를 읽으면 대입이 먼저 필요
`first = second = 0;` 처럼 두 변수가 이미 선언된 상태에서 연쇄 대입도 할 수 있음. 오른쪽 대입부터 처리되어 두 변수에 같은 값이 저장. 각 변수의 값이 다른 규칙에서 나오거나 나중에 별도로 수정될 상황에서 선언을 한 줄씩 두면 확인하기 쉽다.
[교재 연쇄 대입](https://thebook.io/006890/0078/)

## 5.6 상수 사용

`const`는 컴파일할 때 값을 결정하고 이후 대입할 수 없는 상수. `3`이나 `2 + 1`처럼 컴파일러가 값을 계산할 수 있는 식으로 초기화. 예제에서 플레이당 규칙이 항상 세 샷이라고 가정.

```csharp
const int ShotsPerPlay = 3;
int shotsRecorded = 2;
int remaining = ShotsPerPlay - shotsRecorded;

Console.WriteLine($"남은 샷 {remaining}회");
```

```text
남은 샷 1회
```

샷을 기록할수록 바뀌는 값은 `shotsRecorded`에 저장. 플레이당 샷 수를 환경 설정이나 이벤트마다 읽어 오도록 바꾸면 값은 실행 중에 정해지므로 지역 변수나 설정 객체로 받음. 규칙을 코드에 고정해야 하는 지 먼저 결정하면 `const`를 선택하기 쉬움

[교재 5.6](https://thebook.io/006890/0080/) · [C# const](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/const)

## 적용

현재 점수를 표시하거나 합계를 게산할 때 그 변수를 읽는다

```csharp
const int ShotsPerPlay = 3;
int firstShot = 12;
int secondShot = 18;
int thirdShot = 20;

int beforeCorrection = firstShot + secondShot + thirdShot;
thirdShot = 25;
int afterCorrection = firstShot + secondShot + thirdShot;

Console.WriteLine($"샷 {ShotsPerPlay}회");
Console.WriteLine($"셋째 샷 정정 {thirdShot}점");
Console.WriteLine($"합계 {beforeCorrection} -> {afterCorrection}점");
```

```text
샷 3회
셋째 샷 정정 25점
합계 50 -> 55점
```

## Node.js와 Nest비교

- **Node.js / JavaScript** · C#의 `int thirdShot = 20;`에 문자열 `"20"`을 다시 대입하면 컴파일 오류가 난다. JS의 `let thirdShot = 20`에는 같은 문자열을 대입할 수 있음. C#은 초기화 전 지역 변수 읽기를 컴파일 단계에서 잡고, JavaScript는 `let thirdShot;`가 실행된 직후 `undefined`를 준다. C#의 `const`는 컴파일 시간에 값을 정한다. JavaScript의 `const`는 `readConfig()`처럼 실행 중 구한 값을 처음에 넣을 수 있음

- **NestJS / TypeScript** · `let thirdShot: number = 20`에 타입 검사가 적용. HTTP 실제 값은 파이프와 DTO 검증을 거친 뒤 서비스로 전달. 환경에서 읽어 온 총 시도 횟수 역시 설정을 읽는 시점에 변환하고 범위를 확인
