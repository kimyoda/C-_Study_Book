# 02.18. 배열 사용하기

> **.NET 10 LTS C# 14**기준.

## 학습 목표

- 고정 길이 배열이 적합한 데이터와 다른 컬렉션이 적합한 데이터를 구분
- 선언과 생성, 기본값·인덱스·길이의 관계를 설명
- 직사각형 배열과 행마다 길이가 다른 배열을 각각 순회
- `var`와 컬렉션 식을 사용할 때 타입이 어디서 정해지는지 확인

## 18.1 컬렉션

여러 데이터를 하나의 이름으로 관리, 입력의 모양과 필요한 연산에 맞춰 자료구조를 정함. 순서가 있는 고정 수량과, 실행 중 추가할 수 있는 목록, 키로 빠르게 찾아야 하는 자료는 사용 방법이 다름

| 자료구조                   | 계약                                | 예                                     |
| -------------------------- | ----------------------------------- | -------------------------------------- |
| `T[]`                      | 일정한 길이와 0부터 시작하는 인덱스 | 플레이 한 번의 샷 세 개                |
| `List<T>`                  | 필요한 만큼 원소 추가 및 삭제       | 접수 시간이 열려 있는 동안 들어온 요청 |
| `Dictionary<TKey, TValue>` | 키를 통해 대응하는 값 조회          | 회차 ID별 스케줄                       |

```csharp
int[] fixedShots = [12, 18, 20];
var notices = new List<string> { "시작" };
notices.Add("완료");

var scoreByUser = new Dictionary<int, int> { [1201] = 50 };
Console.WriteLine($"{fixedShots.Length}, {notices.Count}, {scoreByUser[1201]}");
```

**출력**

```text
3, 2, 50
```

Dictionary의 `120`은 0부터 시작하는 자리 번호가 아니라 키. 데이터의 순서와 ID의 조회 의미를 섞지 않음

## 18.2 배열

C# 배열은 같은 원소 타입과 고정 길이를 가진 참조 형식. 변수에 배열을 대입하면 배열의 참조가 복사될 수 있음. 배열을 독립적으로 수정하려면 새 배열을 만들거나 복제

```csharp
int[] original = [10, 20, 30];
int[] sameArray = original;
int[] copied = (int[])original.Clone();

sameArray[0] = 99;
Console.WriteLine($"{original[0]}, {sameArray[0]}, {copied[0]}");
```

**출력**

```text
99, 99, 10
```

`sameArray`와 `original`은 같은 배열 인스턴스를 본다. `Clone`은 원소를 얕게 복사. 위 정수처럼 값 형식 원소는 독립된 값을 갖고, 참조 형식 원소의 값은 같은 객체를 가리킬 수 있음. 배열 크기가 필요에 따라 변하는 구현이라면 `List<T>`와 비교.

## 18.3 배열 선언

`int[] scores;`는 참조를 담을 지역 변수를 선언. `new int[3]`은 원소 3개가 있는 새 배열을 만든다. 만들어진 배열의 정수 원소는 0으로, nullable 참조 배열의 원소는 null로 초기화된다. 지역 변수 자체는 값을 대입해야 읽을 수 있음

```csharp
int[] scores = new int[3];
string?[] labels = new string?[2];
scores[1] = 42;
labels[0] = "제출";

Console.WriteLine(string.Join(", ", scores));
Console.WriteLine(labels[1] is null);
```

**출력**

```text
0, 42, 0
True
```

| 구문                             | 의미                                      |
| -------------------------------- | ----------------------------------------- |
| `int[] scores = new int[3]`      | 세 칸 생성 후 타입 기본값 채우기          |
| `int[] scores = { 12, 18, 20 };` | 선언과 동시에 원소를 각각 초기화          |
| `int[] scores = [12, 18, 20];`   | C# 12 이상의 컬렉션 식을 대상 타입에 적용 |

## 18.4 1차원 배열

유효한 인덱스는 `0`부터 `Length - 1`까지. `Length`는 개수. 한 번씩 처리할 때 `foreach`로 원소를, 위치를 함께 확인할 때 `for`로 인덱스를 읽는다

```csharp
int[] scores = [80, 85, 90];
int sum = 0;

for (int i = 0; i < scores.Length; i++)
{
    sum += scores[i];
    Console.WriteLine($"{i + 1}번째: {scores[i]}");
}

if (scores.Length > 0)
{
    decimal average = (decimal)sum / scores.Length;
    Console.WriteLine($"합계 {sum} / 평균 {average.ToString("F1", CultureInfo.InvariantCulture)}");
}
```

**출력**

```text
1번째: 80
2번째: 85
3번째: 90
합계 255 / 평균 85.0
```

`scores[scores.Length]` 는 마지막 원소 다음을 가리켜 범위 오류가 된다. 빈 배열 `Array.Empty<int>()`는 원소가 없음을 정상 결과로 표현할 때 유용. 자리 접근 또는 평균 계산이 필요하면 길이를 먼저 확인

**입력 응용** 교재의 "점수 3개 입력"을 확장하면 각 `ReadLine`을 `TryParse`로 검사하고 성공한 값만 `scores[i]`에 저장. 실패 시 다시 입력받을지, 처리 자체를 종료할 지 정해서 **아직 채워지지 않은 기본값 0**을 실제 점수와 섞지 않음

[교재 18.4](https://thebook.io/006890/0282/) · [합계와 평균](https://thebook.io/006890/0295/) · [입력을 배열에 저장](https://thebook.io/006890/0296/) · [빈 배열](https://thebook.io/006890/0298/)

## 18.5 다차원 배열

`int[,]`는 2차원 직사가형 배열. 모든 행이 같은 수의 열을 가진다. 한 칸을 읽을 때 `[행, 열]`을 쓰고, 차원별 길이는 `GetLength(차원번호)`로 읽는다

```csharp
int[,] scores =
{
    { 10, 20, 30},
    { 40, 50, 60},
};

Console.WriteLine($"차원 {scores.Rank} / 원소 {scores.Length}" );
for (int row = 0; row < scores.GetLength(0); row++)
{
    int sum = 0;
    for (int col = 0; col < scores.GetLength(1); col++)
    {
        sum += scores[row, col];
    }
    Console.WriteLine($"행 {row}: {sum}");
}
int[,,] cube = new int[2, 2, 3];
cube[1, 0, 2] = 47;
Console.WriteLine($"{cube.Rank}차원 / {cube.Length}칸 / {cube[1, 0, 2]}");
```

**출력**

```text
차원 2 / 원소 6
행 0: 60
행 1: 150
3차원 / 12칸 / 47
```

`Length`는 모든 차원을 곱한 전체 개수. 행을 도는 조건에 `Length`를 사용하면 실제 행 수를 지나갈 수 있음. 행·열이라는 이름은 문서와 호출자 사이의 약속으로 서울 지점별 일벌 집계 같은 표에 어느 축을 먼저 쓰는지도 적는다.

[교재 18.5](https://thebook.io/006890/0299/) · [Rank와 GetLength](https://thebook.io/006890/0308/)

## 18.6 가변 배열

`int[][]`는 배열 안에 다른 배열을 담는 구조. 각 행의 길이를 다르게 만들 수 있음. 개별 행 역시 만들어진 인스턴스의 길이는 고정되어 있고, 더 긴 행이 필요하면 행을 새 배열로 바꾼다

```csharp
int[][] attempts = [[12, 18], [], [20, 16, 15]];

for (int row = 0; row < attempts.Length; row++)
{
    int[] shots = attempts[row];
    int total = 0;
    foreach (int shot in shots)
    {
        total += shot;
    }
    Console.WriteLine($"플레이 {row}: {shots.Length}타 / {total}점");
}
```

**출력**

```text
플레이 0: 2타 / 30점
플레이 1: 0타 / 0점
플레이 2: 3타 / 51점
```

`new int[3][]`로 바깥 배열만 만들면 각 행을 아직 채우지 않은 상태. 이후 행마다 배열을 대입하거나 값이 없는 행을 약속된 방식으로 처리한다. `[row][col]`로 읽을 때에 행과 열 범위를 따로 확인

## 18.7 var 키워드로 배열 선언

`var`를 쓰면 초기식에서 타입을 추론

```csharp
var scores = new[] { 12, 18, 20};
var largeCounts = new[] { 1, 10_000_000_000L };
int[] collected = [3, 6, 9];

Console.WriteLine(scores.GetType().Name);
Console.WriteLine(largeCounts.GetType().Name);
Console.WriteLine(collected.Length);
```

**출력**

```text
Int32[]
Int64[]
3
```

`var scores = [12, 18, 20];`은 대상 타입을 알 수 없어 컴파일되지 않음. `var scores = new[] { 12, 18, 20};` 또는 `int[] scores = [12, 18, 20];`로 선언

[교재 18.7](https://thebook.io/006890/0310/) · [Microsoft Learn · 배열](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/arrays) · [컬렉션 식](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/collection-expressions)
