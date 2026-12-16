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
