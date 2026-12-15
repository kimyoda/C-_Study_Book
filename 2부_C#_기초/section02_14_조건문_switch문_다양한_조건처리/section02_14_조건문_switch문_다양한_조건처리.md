# 02.14. 조건문: switch 문으로 다양한 조건 처리하기

> **.NET 10 LTS C# 14**기준.

## 학습 목표

- 하나의 값을 기준으로 `case`와 `default` 중 실행한 경로를 선택
- 여러 레이블이 같은 동작을 공유할 때와 개별 동작을 구분
- `switch` 문을 실행용, `switch` 식을 결과값 계산용으로 읽음

## 14.1 switch 문 소개

`switch`는 조건에 맞는 `case`를 찾아 실행. 해당하는 `case`를 찾지 못하면 `default`가 있을 때 경로를 사용. `break`는 예에서 `switch`를 끝냄. 내용이 없는 여러 `case` 레이블을 나란히 두어 같은 동작을 공유할 수 있음. 실행문이 있는 구간은 `break`, `return` 등으로 흐름을 명시

```csharp
string state = "queued";

switch (state)
{
    case "queued":
    case "retry":
        Console.WriteLine("대기열");
        break;
    case "running":
        Console.WriteLine("처리 중");
        break;
    default:
        Console.Write("알 수 없는 상태");
        break;
}
```

**출력**

```text
대기 중
처리 중
알 수 없는 상태
```

`대기열`, `retry`도 같은 구간을 실행 `done`은 `default`로 한다

## 14.2 switch 문 사용

콘솔에서 받은 명령을 공백 제거와 소문자 변환으로 정규화한 뒤 분기. 대소문자 규칙이 다르면 같은 정규화가 필요한지 확인

```csharp
string command = " STATUS ";
switch (command.Trim().ToLowerInvariant())
{
    case "start":
        Console.WriteLine("작업 시작");
        break;
    case "status":
        Console.WriteLine("작업 조회");
        break;
    default:
        Console.WriteLine("지원하지 않는 명령");
        break;
}
```

**출력** 각 command 내용에 따라 아래와 같이 나옴

```text
작업 조회
작업 시작
지원하지 않는 명령
```

### switch 식으로 값 계산

```csharp
int statusCode = 404;

string category = statusCode switch
{
    >= 200 and < 300 => "성공",
    429 => "요청 제한",
    >= 400 and < 500 => "요청 오류",
    >= 500 and < 600 => "서버 오류",
    _ => "기타",
};
Console.WriteLine(category);
```

**출력**

```text
요청 제한
성공
요청 오류
```

`요청 제한`, `429`를 넓은 4xx 패턴보다 먼저 둔다. `_`는 앞의 패턴에 맞지 않는 값을 처리. `when` 절은 패턴이 일치한 뒤 추가 불리언 조건을 검사할 때 사용

[교재 14.2](https://thebook.io/006890/0228/) · [입력 선택 예제](https://thebook.io/006890/0229/) · [Microsoft Learn · switch 식](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/switch-expression)
