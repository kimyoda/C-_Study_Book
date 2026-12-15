## 2*6*정수와 실수 형식

### 1. `byte`가 저장할 수 있는 정수의 범위는?

- A. `-128~127`
- B. `0~256`
- C. `0~255`
- D. `-255~255`

<details>
<summary>정답과 해설</summary>

**정답 C**

- A. 이 범위는 부호 있는 8비트 형식 `sbyte`에 해당
- B. 8비트가 표현하는 256가지 값은 `0`부터 `255`까지다.
- C. `byte.MinValue`는 `0`, `byte.MaxValue`는 `255`이다.
- D. `byte`는 부호 없는 형식이라 음수를 담을 수 없다

</details>

### 2. `-3_000_000_000과 3_000_000_000`을 둘 다 저장할 수 있는 정수 형식은?

- A. `int`
- B. `long`
- c. `unit`
- D. `short`

<details>
<summary>정답과 해설</summary>

**정답 B**

- A. 두 값 모두 부호 있는 32비트 `int`의 범위를 벗어났음
- B. 부호 있는 64비트 정수인 `long`은 두 값을 모두 담을 수 있음
- C. `uint`는 양수 쪽 값은 담을 수 있으나 음수는 담을 수 없다
- D. `short`는 16비트 정수 형식이다

</details>

### 3. `byte a = 200; byte b = 100;`일 때 `a + b`의 값과 형식은 무엇인지

- A. `300`, `int`
- B. `44`, `byte`
- C. `300`, `byte`
- D. `byte` 두 개는 더할 수 없어 컴파일 오류가 발생

<details>
<summary>정답과 해설</summary>

**정답 A**

- A. 두 `byte` 피연산자가 `int`로 승격되어 합계 `300`을 만든다
- B. 이 덧셈 자체는 `int`에 일어나므로 `44`로 순환되지 않음
- C. `300`은 `byte.MaxValue`인 `255`를 넘는다
- D. `byte`끼리 더하는 식은 유효하며 결과의 형식이 `int`이다

</details>

### 4. `int count = int.MaxValue;`일 때 두 식의 동작은 각각 무엇인지

```csharp
unchecked(count + 1)
checked(count + 1)
```

- A. 두 식 모두 `-2147483648`을 만듬
- B. 두 식 모두 `OverflowException`을 발생
- C. 첫 식은 예외, 둘째 식은 `-2147483648`
- D. 첫 식은 `-2147483648`, 둘째 식은 `OverflowException`을 발생

<details>
<summary>정답과 해설</summary>

**정답 D**

- A. `checked`는 정수 범위 초과를 예외로 알려준다
- B. `unchecked`에서 이 덧셈 결과는 `int.MinValue`로 순환
- C. 범위 초과 검사에 따라 예외가 발생하는 쪽은 두 번째 식이다.
- D. 두 식 모두 `int.MaxValue`를 넘는다. `unchecked` 순환하고 `checked`는 예외를 발새캠

</details>

### 5. 다음 코드에 `a`와 `b`의 값은 각각 무엇인지

```csharp
int seconds = 3_000_000;
long a = unchecked(seconds * 1_000);
long b = (long)seconds * 1_000;
```

- A. `3000000000`, `3000000000`
- B. `-1294967296`, `-1294967296`
- C. `-1294967296`, `3000000000`
- D. `3000000000`, `-1294967296`

<details>
<summary>정답과 해설</summary>

**정답 C**

- A. 마지막 대입으로 `thirdShot`은 `25`가 된다.
- B. `previousShot`에 복사 시점의 정수 값 `20`이 남는다.
- C. `previousShot`은 정정 전 값, `thirdShot`은 정정 후 값을 저장.
- D. 출력 순서는 `previousShot`, `thirdShot`이다.

</details>

### 6. `unit remaining = 0;`일 때 `unchecked(remaining - 1u)`의 결과는 무엇인지?

- A. `-1`
- B. `4294967295`
- C. `0`
- D. `overflowException`

<details>
<summary>정답과 해설</summary>

**정답 B**

- A. `uint` 범위에 `-1`이 없음
- B. 부호 없는 32비트 정수의 최솟값에서 `1`을 빼면 이 `unchecked` 식은 `uint.MaxValue`로 순환
- C. `unchecked`는 값을 최솟값에 고정하는 동작을 제공하지 않음
- D. 이 식을 `checked`로 평가하면 `OverflowException`이 발생

</details>

### 7 `12.5F`, `12.5M`, `12L`의 형식은?

- A. `float`, `decimal`, `long`
- B. `double`, `decimal`, `long`
- C. `float`, `double`, `int`
- D. `decimal`, `float`, `long`

<details>
<summary>정답과 해설</summary>

**정답 A**

- A. `F`는 `float`, `M`은 `decimal`, `L`은 `long`을 지정
- B. 접미사가 없는 `12.5`가 기본적으로 `double`이다
- C. `M`이 붙은 실수는 `decimal`, `L`이 붙은 여기의 정수는 `long`이다.
- D. `F`와 `M`에 대응하는 형식의 순서가 바뀜

</details>

### 8. 다음 두 비교의 결과는 각각 무엇인지

```csharp
0.1 + 0.2 == 0.3
0.1m + 0.2m == 0.3m
```

- A. `True`, `True`
- B. `False`, `False`
- C. `True`, `False`
- D. `False`, `True`

<details>
<summary>정답과 해설</summary>

**정답 D**

- A. 첫 번째 `double` 덧셈 결과와 `0.3` 리터럴 근삿값에 차이가 있음
- B. `decimal`은 예의 10진 소수들을 정확히 표현
- C. `m`을 붙인 두 번째 비교에 두 값이 같음
- D. 첫 식은 근삿값 비교로 `False`, 둘째 식은 `decimal` 값이 일치해 `True`

</details>

### 9. `11 / 4`와 `11 / 4m`의 계산 결과는

- A. `2.75`, `2.75`
- B. `2`, `2`
- C. `2`, `2.75`
- D. `3`, `2.75`

<details>
<summary>정답과 해설</summary>

**정답 C**

- A. 첫 식은 두 피연산자가 정수라 소수 부분을 버린다
- B. 두 번째 식은 `4m` 때문에 `decimal` 나눗셈이 된다
- C. 정수 나눗셈은 `2`, `decimal` 나눗셈은 `2.75`를 만든다
- D. 정수 나눗셈은 결과를 가까운 정수 `3`으로 반올림하지 않음

</details>

### 10. `decimal average = 2.756m;`일 때 다음 코드 동작은

```csharp
Console.WriteLine(FormattableString.Invariant($"{average:F2}"));
```

- A. `2.75`를 표시하고 `average`도 `2.75m`으로 바뀐다
- B. `2.76`을 표시하고 `average`는 `2.756m`으로 유지.
- C. `2.756`을 표시하고 `average`는 `2.76m`으로 바뀐다
- D. `F2`는 `decimal`에 사용할 수 없어 오류가 발생.

<details>
<summary>정답과 해설</summary>

**정답 B**

- A. `F2`는 표시할 때 반올림해 소수 두 자리를 보여준다
- B. 출력 문자열은 `2.76`이지만 `average`에 새 값을 대입하지 않음
- C. 서식은 출력 문자열의 자릿수에 적용된다
- D. `F2`는 `decimal` 값을 고정 소수점 형식으로 표시할 때 사용할 수 있음
