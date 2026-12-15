# 02.10. 할당 연산자와 증감 연산자 사용

> **.NET 10 LTS C# 14**기준.

## 학습 목표

- 대입 전후에 어떤 값이 바뀌는지 추적
- 임시 변수와 튜플로 값을 맞바꾸는 과정을 비교
- 전위·후위 증감에서 식이 제공하는 값과 저장된 값을 나누어 확인

## 10.1 할당 연산자

`=`는 먼저 오른쪽 평가 한 뒤 왼쪽 저장 위치에 값을 넣는다. `==`는 값이 같은지 검사하는 비교 연산자다. `+=`, `-=`, `*=`, `/=`, `%=`는 현재 값을 사용해 계산한 뒤 같은 위치에 결과를 저장

```csharp
int oldScore = 42;
int newScore = 47;

int temporary = oldScore;
oldScore = newScore;
newScore = temporary;
Console.WriteLine($"{oldScore}, {newScore}");

(oldScore, newScore) = (newScore, oldScore);
Console.WriteLine($"{oldScore}, {newScore}");

int stock = 10;
stock -= 4;
stock += 2;
Console.WriteLine(stock);
```

**출력**

```text
47, 42
42, 47
8
```

임시 변수는 첫 대입으로 이전 값이 사라지기 전에 저장. 튜플 대입에서 오른쪽 두 값을 준비해 왼쪽 두 위치에 대입하도록 표현. `+=`가 선택한 저장 위치를 한 번 평가

```csharp
int[] scores = [10, 20];
int index = 0;
scores[index++] += 3;
Console.WriteLine($"{scores[0]}, {scores[1]} / index={index}");
```

**출력**

```text
13, 20 / index=1
```

별도의 읽기와 쓰기로 풀어 쓸 때에도 배열 인덱스가 몇 번 움직이는지 확인

[교재 10.1](https://thebook.io/006890/0157/) · [값 교환](https://thebook.io/006890/0158/)

## 10.2 증감 연산자

`++`는 1을 더하고 `--`는 1을 뺀다. 전위 `++count`는 증가한 값을 식에 제공. 후위 `count++`는 증가 전 값을 식에 제공하며 변수 자체는 증가한다. 차이는 대입이나 메서드 인수처럼 식의 값을 읽는 자리에서 드러난다

```csharp
int count = 2;
int prior = count++;
int next = ++count;

Console.WriteLine($"후위 결과: {prior}");
Console.WriteLine($"전위 결과: {next}");
Console.WriteLine($"저장된 값: {count}");
```

**출력**

```text
후위 결과: 2
전위 결과: 4
저장된 값: 4
```

| 문장              | 값        | 실행 뒤 `count` |
| ----------------- | --------- | --------------- |
| `prior = count++` | 이전 값 2 | 3               |
| `next = ++count`  | 증가 값 4 | 4               |

동작 순서가 중요하면 조회할 값과 변경을 별도 문장으로 밝힘. 다음 번호를 기록하고 상태를 바꾸려면 `int issued = count`와 `count++;`를 나눠 값 변화를 확인

[교재 10.2](https://thebook.io/006890/0161/) · [전위·후위 예제](https://thebook.io/006890/0162/)
