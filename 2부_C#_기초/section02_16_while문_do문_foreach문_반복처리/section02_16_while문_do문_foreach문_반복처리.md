# 02.16. while 문과 do 문, foreach 문으로 반복 처리

> **.NET 10 LTS C# 14**기준.

## 학습 목표

- 반복 전 검사, 반복 후 검사, 원소를 순회하는 방식의 차이를 설명
- 반복을 끝내는 변수와 그 변수가 바뀌는 지점을 찾음
- 현재 상태에 다음 상태를 게산할 때 값의 덮어쓰기를 방지

## 16.1 while 문

`while`은 본문 전에 조건을 확인. 조건이 참인 동안 반복, 처음부터 거짓이면 본문을 한 번도 실행하지 않음. 반복마다 조건에 영향을 주는 값이 바뀌는지 확인

```csharp
/* while 문 */
int index = 1;
int total = 0;
while (index <= 5)
{
    total += index;
    index++;
}
Console.WriteLine(total);

int remaining = 3;
while (remaining > 0)
{
    Console.WriteLine($"남은 작업: {remaining}");
    remaining--;
}
```

**출력**

```text
15
남은 작업: 3
남은 작업: 2
남은 작업: 1
```

`15` 다음에 `남은 작업: 3`, `남은 작업: 2`, `남은 작업: 1`순으로 출력. 두 번째 반복의 `remaining`이 처음0이면 출력할 줄이 없음.

## 16.2 피보나치 수열을 while 문으로 표현

두 항이 `current`, `next`일 때 다음 상태는 `next`와 `current + next`다. 첫 변수를 먼저 덮어쓰면 합에 필요한 이전 값이 사라지므로 합을 별도 변수에 저장하거나 튜플 대입을 쓴다

```csharp
int current = 0;
int next = 1;
 int count = 0;

while (count < 7)
{
    Console.WriteLine(current);
    int sum = current + next;
    current = next;
    next = sum;
    count++;
}
```

```text
0
1
1
2
3
5
8
```

**출력**: `0`, `1`, `1`, `2`, `3`, `5`, `8`이 한 줄씩 나온다

| 출력 직전 두 값 | 저장하는 합 | 상태 전환 뒤 두 값 |
| --------------- | ----------- | ------------------ |
| 0, 1            | 1           | 1, 1               |
| 1, 1            | 2           | 1, 2               |
| 1, 2            | 3           | 2, 3               |

`(current, next) = (next, current + next);`도 같은 전환을 표현. 수열을 더 길게 계산할 때 누적 값이 정수 범위를 넘는 시점도 살펴본다

## 16.3 do while 반복문으로 최소 한 번은 실행

`do / while`은 본문을 먼저 실행하고 끝에서 반복 조건을 검사.

```csharp
int retryLimit = 0;
int calls = 0;
do
{
    calls++;
} while (calls < retryLimit);
Console.WriteLine($"실행 횟수: {calls}");

int value = 1;
int total = 0;
do
{
    if (value % 3 == 0 && value % 4 == 0)
    {
        total += value;
    }
    value++;
} while (value <= 100);
Console.WriteLine($"공배수 합: {total}");
```

**출력**

```text
실행 횟수: 1
공배수 합: 432
```

`실행 횟수: 1`과 `공배수 합: 432`

제한이 "0이면 실행 금지"라는 업무 의미면 선검사 `while` 또는 바깥의 조건문이 필요.

## 16.4 foreach 문으로 배열 반복

`foreach`는 컬렉션에서 원소를 하나씩 꺼내 본문에 전달. 인덱스가 별도로 필요하지 않은 순회에 적합. 일반 배열의 원소를 자리에 다시 저장해야 한다면 인덱스로 위치를 지정하는 `for`를 사용할 수 있음

```csharp
int[] points = [12, 18, 20];
int total = 0;
foreach (int point in points)
{
    total += point;
}
Console.WriteLine(total);

foreach (char unit in "A한")
{
    Console.WriteLine(unit);
}
```

**출력**

```text
50
A
한
```

`50`, `A`, `한`이 한 줄씩 나옴. 문자열 순회에서 받는 단위는 `char`.
