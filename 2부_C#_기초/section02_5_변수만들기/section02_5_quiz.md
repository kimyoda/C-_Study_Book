## 2*5*변수만들기\_quiz

### 1. `int thirdShot = 20;`에서 `int`, `thirdShot`, `20`의 역할은 각각 무엇인지

- A. 변수 이름, 형식, 초기값
- B. 형식, 변수 이름, 초기값
- C. 형식, 초기값, 변수 이름
- D. 초기값, 변수 이름, 형식

<details>
<summary>정답과 해설</summary>

**정답 B**

- A. 변수 이름은 `thirdShot`이다.
- B. `int`는 정수 형식, `thirdShot`은 이름, `20`은 초기값.
- C. `thirdShot`으로 변수에 접근하고 `20`이 그 변수에 저장
- D. `int`는 변수에 저장할 수 있는 값의 형식을 지정

</details>

### 2. `Console.WriteLine(1_000);`을 실행하면 무엇이 출력되는 지

- A. `1_000`
- B. `1,000`
- c. `1000`
- D. `1`

<details>
<summary>정답과 해설</summary>

**정답 C**

- A. `_` 소스 코드의 숫자를 읽기 쉽게 구분
- B. 쉼표를 표시하려면 출력 서식을 별도로 지정해야 한다
- C. `1_000`은 정수 리터럴 `1000`과 같은 값을 나타낸다
- D. 구분자 앞뒤의 숫자가 모두 하나의 정수 리터럴을 이룬다

</details>

### 3. `int firstShot = 12;` 다음에 그 값을 출력하는 코드는 무엇인지

- A. `Console.WriteLine(firstShot);`
- B. `Console.WriteLine(FirstShot);`
- C. `Console.WriteLine("firstShot");`
- D. `Console.WriteLine('firstShot');`

<details>
<summary>정답과 해설</summary>

**정답 A**

### 4. 다음 코드를 빌드하면 어떻게 되나요?

```csharp
int normalScore, practiceScore = 50;
Console.WriteLine(normalScore);
```

- A. `0`이 출력된다
- B. `50`이 출력된다
- C. 같은 줄에 변수를 두 개 선언한 부분에서 오류가 발생
- D. `normalScore`에 값이 대입되지 않아 오류가 발생

<details>
<summary>정답과 해설</summary>

**정답 D**

- A. 지역 변수는 값을 읽기 전에 대입해야 한다
- B. `50`은 `practiceScore`에만 들어간다
- C. 같은 형식의 지역 변수는 쉼표로 이어 선언할 수 있음
- D. 선언만 한 `normalScore`를 `WriteLine`에서 읽으려 하므로 컴파일 오류가 발생

</details>

### 5. 다음 코드 출력은 무엇인지

```csharp
int thirdShot = 20;
int previousShot = thirdShot;
thirdShot = 25;

Console.WriteLine($"{previousShot}, {thirdShot}");
```

- A. `20, 20`
- B. `25, 25`
- C. `20, 25`
- D. `25, 20`

<details>
<summary>정답과 해설</summary>

**정답 C**

- A. 마지막 대입으로 `thirdShot`은 `25`가 된다.
- B. `previousShot`에 복사 시점의 정수 값 `20`이 남는다.
- C. `previousShot`은 정정 전 값, `thirdShot`은 정정 후 값을 저장.
- D. 출력 순서는 `previousShot`, `thirdShot`이다.

</details>

### 6. 코드에 두 번 출력되는 값은 무엇인지

```csharp
int first = 12;
int second = 18;
int total = first + second;

second = 21;
Console.WriteLine(total);

total = first + second;
Console.WriteLine(total);
```

- A. `33`, `33`
- B. `30`, `33`
- C. `30`, `30`
- D. `12`, `21`

<details>
<summary>정답과 해설</summary>

**정답 B**

- A. 첫 출력 시점 `total`에 처음 계산한 값이 남는다.
- B. 처음에 `12 + 18`인 `30`, 다시 계산한 뒤에 `12 + 21`인 `33`이다
- C. 두 번째 대입은 정정된 `second`로 합계를 계산
- D. 두 출력문 모두 개별 점수 대신 `total`을 읽는다

</details>

### 7 `firstShot`과 `secondShot`을 한 문장에 `int`로 선언하고 각각 `12`, `18`로 초기화하는 코드는 무엇인지

- A. `int firstShot = 12, secondShot = 18;`
- B. `int firstShot, secondShot = 18;`
- C. `int firstShot = 12, secondShot = "18";`
- D. `int firstShot = 12; secondShot = 18;`

<details>
<summary>정답과 해설</summary>

**정답 A**

- A. 쉼표 앞뒤의 두 변수에 초기값을 각각 지정
- B. 이 문장은 `secondShot`만 초기화
- C. `"18"`은 문자열 리터럴이라 `int` 변수에 바로 대입할 수 없음
- D. `secondShot = 18;`은 이미 선언한 이름에 값을 대입하는 문장

</details>

### 8. 다음 코드의 출력은?

```csharp
int first = 12, second = 18;
first = second = 0;
Console.WriteLine($"{first}, {second}");
```

- A. `0, 18`
- B. `12, 0`
- C. `18, 0`
- D. `0, 0`

<details>
<summary>정답과 해설</summary>

**정답 D**

### 9. 플레이당 샷 수를 컴파일 시간 상수로 올바르게 선언한 코드는 무엇인지

- A. `const int ShotsPerPlay;`
- B. `const int ShotsPerPlay = int.Parse("3");`
- C. `const int ShotsPerPlay = 2 + 1;`
- D. `const int ShotsPerPlay = 3; ShotsPerPlay = 4;`

<details>
<summary>정답과 해설</summary>

**정답 C**

- A. `const`는 선언할 때 초기값이 필요
- B. `int.Parse`는 프로그램 실행 중 호출하는 메서드
- C. 컴파일러가 `2 + 1`을 계산해 상수값 `3`을 정할 수 있음
- D. 첫 선언은 유효하나 상수에 다시 값을 대입하면 컴파이 오류가 발생

</details>

### 10. 이벤트마다 앱이 시작될 때 설정 파일에 샷 수를 읽는다. 이 값은 어디에 보관하는 게 적절한지

- A. `const int`
- B. `int` 변수
- C. `bool` 변수
- D. 정수 리터럴 하나

<details>
<summary>정답과 해설</summary>

**정답 B**

- A. `const` 초기값은 컴파일 할 때 정할 수 있어야 한다
- B. 실행 중 읽어서 정수로 변환한 샷 수는 `int` 변수에 저장할 수 있음
- C. `bool`은 참과 거짓을 표현
- D. 정수 리터럴은 소스에 직접 적은 고정값이다
