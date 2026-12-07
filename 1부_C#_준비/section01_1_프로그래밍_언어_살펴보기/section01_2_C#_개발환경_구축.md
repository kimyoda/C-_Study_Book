# 01.2. C# 개발 환경 구축하기 - 비주얼 스튜디오 세팅

> **.NET 10 LTS, C# 14** 기준.

## 학습 목표

- IDE, .NET SDK, 런타임을 각각 언제 사용하는지 설명
- Windows나 macOS에 SDK를 확인하고 `net10.0` 콘솔 프로젝트 실행
- 코드 파일과 프로젝트 파일, 빌드 산출물 위치를 구분

## 2.1 비주얼 스튜디오 2019 커뮤니티

교재 Visual Studio 2019 Community 화면은 프로젝트 생성, 코드 편집과 실행 도구를 안내. 지금 같은 흐름을 Visual Studio 2026 Community나 VS Code에 따라갈 수 있음.
**`net10.0`을 대상으로 Visual Studio를 쓸 때 Microsoft가 지원하는 버전은 18.0 이상** 18.x는 Visual Studio 2026에 해당

| 개발 환경                     | 설치 구성                        | 사용할 기능                                     |
| ----------------------------- | -------------------------------- | ----------------------------------------------- |
| Windows에 통합 IDE 사용       | Visual Studio 2026 Community     | 템플릿, 오류 목록, 실행, 중단점 디버깅          |
| Windows, macOS에 VS Code 사용 | .NET 10 SDK, VS Code, C# Dev Kit | C# 편집 지원과 디버깅, 터미널 실행              |
| 이미 쓰는 편집기가 있음       | .NET 10 SDK와 현재 편집기        | `dotnet` CLI로 동일한 프로젝트 생성, 빌드, 실행 |

Visual Studio는 프로젝트를 보고 편집하는 도구. .NET SDK는 실제로 빌드를 수행할 도구 모음이며 런타임을 포함. 런타임은 빌드된 앱 실행을 맡는다
설치 화면에 **.NET 10 SDK**를 고르면 3장부터 필요한 프로젝트 생성과 컴파일을 할 수 있음

### Visual Studio를 해야하는지

아님. 필수 도구는 **.NET 10 SDK 하나**고, 편집기는 취향대로 고른다. Visual Studio를 사용하는 것은 설명을 맞추기 위해서, `Console.WriteLine` 같은 C# 문법이나 `dotnet` 명령은 어떤 편집기에서 똑같이 동작.
문서 실습은 **VS Code + .NET 10 SDK**조합으로 끝까지 따라갈 수 있음

| 구분                      | 필수              | 설명                                                                                                               |
| ------------------------- | ----------------- | ------------------------------------------------------------------------------------------------------------------ |
| .NET 10 SDK               | **필수**          | 빌들와 실행을 실제로 수행. 편집기와 상관없이 필요                                                                  |
| 편집기, IDE               | 하나만 선택       | VS Code, Visual Studio, JetBranins Rider 등. 소스 파일을 편집하고 `dotnet`을 대신 호출해 주는 도구                 |
| C# Dev Kit (VS Code 확장) | 권장, 필수는 아님 | C# 확장이 언어 지원(자동 완성, 오류 표시)을 맡고, Dev Kit이 솔루션 탐색기, 프로젝트 템플릿, 테스트 탐색기를 더한다 |

- **macOS면 선택지가 사실상 VS Code다.** Visual Studio for Macdms 2024년 8월 31일 지원 종료, Microsoft도 Mac 사용자에게 VS Code와 C# Dev Kit을 대안으로 안내. Visaul Studio 2026은 Windows용
- **C# Dev Kit 라이선스**: 개인, 학습, 오픈소스 용도는 무료고 Visual Studio Community와 같은 조건. 회사 업무에 쓸 때는 조직 규모에 따라 Visual Studio 유료 구독이 필요할 수 있으니 라이선스 조건을 확인. 문서처럼 개인 학습이면 문제가 없음
- Dev Kit 없이 오픈소스 **C# 확장만** 설치해도 편집과 실행은 가능.

[교재 2.2](https://thebook.io/006890/0013/) · [Visual Studio 설치](https://learn.microsoft.com/en-us/visualstudio/install/install-visual-studio?view=visualstudio) · · [macOS .NET 설치](https://learn.microsoft.com/en-us/dotnet/core/install/macos)

## 2.2 비주얼 스튜디오 2019 설치

교재 설치 순서를 참고해, 사용할 VS Code와 .NET 10 SDK를 준비

문서 실습 기준 환경. 순서는 **SDK -> VS Code -> 확장 -> 확인**

1. **.NET 10 SDK를 설치** [.NET 10 SDK 다운로드](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) 페이지에서 내 OS용 설치 파일을 받는다

- macOS: **Mac에 관하여**칩을 확인. Apple Silicon(M1 이후)은 **Arm64**, Intel 기반 Mac은 **x64** 항목을 고른다
- Windows: ARM 기반 PC라면 다운로드 항목과 설치한 SDK의 아키텍처가 맞는지 확인

2. **VS Code를 설치한다** 이미 설치돼 있으면 건너뛴다
3. **C# Dev Kit을 설치한다** 왼쪽 활동 표시줄의 확장(Extensions) 아이콘을 열고 `C# Dev Kit`을 검색. 게시자가 **Microsoft**인지 확인, **Install**을 누른다. C# 확장과 IntelliCode for C# Dev Kit이 함께 설치.

- 설치가 끝나면 시작 안내(walkthrough)가 열린다. 여기에 .NET SDK 설치 버튼이 있으나 1단계에서 이미 설치했으면 누르지 않아도된다. 안내를 닫았다면 명령 팔레트에서 `Welcome: Open Walkthrough`로 다시 열 수 있음

4. **VS Code 안에서 터미널을 새로 열어 SDK를 확인** 메뉴의 **Terminal -> New Terminal**을 선택한 뒤 공통 확인 명령을 실행. SDK를 설치하기 전 열어 둔 터미널은 새 설치를 인식하지 못할 수 있으므로 SDK 설치 후 연 터미널에서 확인

macOS에서 명령 팔레트에 `Shell Command: Install 'code' command in PATH`를 한 번 실행해 두면 터미널에 `code .`로 현재 폴더를 VS Code로 열 수 있어 편한다
[VS Code에서 .NET 사용하기](https://code.visualstudio.com/docs/languages/dotnet) · [.NET Hello World 튜토리얼](https://dotnet.microsoft.com/learn/dotnet/hello-world-tutorial/edit)

### Windows에 Visual Studio로 준비

Windows에서 IDE 하나로 끝내고 싶을 때 고르는 선택지. VS Code를 쓴다면 이 부분은 건너뛴다

1. Visual Studio Community를 설치
2. 설치 관리자에서 **.NET 데스크톱 개발(.NET desktop development)** 워크로드를 선택. 설치가 끝난 뒤 새 프로젝트에 C# **콘솔앱(Console App)** 템플릿이 보이는지 확인할 수 있음
3. 설치가 끝나면 터미널을 새로 열고 아래의 공통 확인 명령을 실행. 콘솔 프로젝트 대상 프레임워크에 **.NET 10**을 선택

[Visual Studio 설치](https://learn.microsoft.com/en-us/visualstudio/install/install-visual-studio?view=visualstudio) · [.NET 10 SDK 다운로드](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) · [macOS .NET 설치](https://learn.microsoft.com/en-us/dotnet/core/install/macos)

### SDK가 준비됐는지 확인

```bash
dotnet --list-sdks
dotnet --version
dotnet --info
```

### 명령어 입력 후

```bash
% dotnet --list-sdks
10.0.404 [/usr/local/share/dotnet/sdk]

% dotnet --version
10.0.404
% dotnet --info
.NET SDK:
 Version:           10.0.404
 Commit:            2ab2854867
 Workload version:  10.0.400-manifests.ad9f6d83
 MSBuild version:   18.9.15+2ab285486

런타임 환경:
 OS Name:     Mac OS X
 OS Version:  26.5
 OS Platform: Darwin
 RID:         osx-arm64
 Base Path:   /usr/local/share/dotnet/sdk/10.0.404/

설치된 .NET 워크로드:
표시할 설치된 워크로드가 없습니다.
새 매니페스트를 설치할 때 use workload sets 사용하도록 구성됩니다.
워크로드 집합이 설치되어 있지 않습니다. "dotnet workload restore"를 실행하여 워크로드 집합을 설치하세요.

Host:
  Version:      10.0.15
  Architecture: arm64
  Commit:       8e0f8ed231

.NET SDKs installed:
  10.0.404 [/usr/local/share/dotnet/sdk]

.NET runtimes installed:
  Microsoft.AspNetCore.App 10.0.15 [/usr/local/share/dotnet/shared/Microsoft.AspNetCore.App]
  Microsoft.NETCore.App 10.0.15 [/usr/local/share/dotnet/shared/Microsoft.NETCore.App]

Other architectures found:
  None

Environment variables:
  Not set

global.json file:
  Not found

Learn more:
  https://aka.ms/dotnet/info

Download .NET:
  https://aka.ms/dotnet/download
```

| 명령                 | 확인값                                                                               |
| -------------------- | ------------------------------------------------------------------------------------ |
| `dotnet --list-sdks` | 설치된 SDK 버전과 경로. 목록에 `10.0.xxx` 계열이 있는지 확인                         |
| `dotnet --version`   | **현쟈 폴더에 선택된** SDK 버전. 다른 SDK도 설치돼 있으면 표시 버전이 달라질 수 있음 |
| `dotnet --info`      | SDK·런타임, 아키텍처, 실행 환경에 대한 상세 정보                                     |

`10.0.xxx`은 버전의 형태를 보여 주는 표기. 실제 숫자는 설치한 업데이트에 따라 다름. 여러 SDK가 설치된 환경에서 상위 폴더에 있는 `global.json`이 특정 SDK 선택을 요구할 수 있음. 프로젝트를 `net10.0`으로 설정하는 것은 앱의 대상 프레임워크를 지정하는 일

[dotnet CLI](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet) · [global.json](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json)

### 설치 확인용 콘솔 프로젝트

작업 파일을 둘 **상위 폴더**에서 아래 세 줄을 차례대로 실행. Windows PowerShell과 macOS 터미널에서 같은 명령을 쓴다

```bash
dotnet new console --framework net10.0 -n MiniScore
cd MiniScore
dotnet
```

새 콘솔 템플릿을 수정하기 전 실행하면 기본 인사말을 읽을 수 있음

```text
Hello, World!
```

VS Code에 같은 이름의 프로젝트를 이미 만들었으면 IDE에서 열어 둔 프로젝트 `MiniScore.csproj`가 있는 경로로 이동해서 `dotnet run`부터 실행. 최초 실행에 뜨는 SDK 안내나 빌드 메시지는 프로그램이 표시하는 한 줄과 구분해서 읽는다.

```bash
% export PATH="/usr/local/share/dotnet:$PATH"
% dotnet --version
10.0.404
% dotnet new console --framework net10.0 -n MiniScore

.NET 10.0을(를) 시작합니다.
---------------------
SDK 버전: 10.0.404

원격 분석
---------
.NET 도구는 사용자 환경 개선을 위해 사용량 현황 데이터를 수집합니다. Microsoft에서 데이터를 수집하여 커뮤니티와 공유합니다. 원하는 셸을 사용하여 DOTNET_CLI_TELEMETRY_OPTOUT 환경 변수를 '1' 또는 'true'로 설정하여 원격 분석을 옵트아웃할 수 있습니다.

.NET CLI 도구 원격 분석에 대한 자세한 내용은 https://aka.ms/dotnet-cli-telemetry를 참조하세요.

----------------
ASP.NET Core HTTPS 개발 인증서를 설치했습니다.
인증서를 신뢰하려면 'dotnet dev-certs https --trust'를 실행하세요.
HTTPS에 관한 자세한 정보: https://aka.ms/dotnet-https

----------------
첫 번째 앱 작성: https://aka.ms/dotnet-hello-world
새로운 기능 확인: https://aka.ms/dotnet-whats-new
설명서 살펴보기: https://aka.ms/dotnet-docs
GitHub에서 문제 보고 및 소스 찾기: https://github.com/dotnet/core
사용 가능한 명령을 보려면 'dotnet --help'를 사용하거나 https://aka.ms/dotnet-cli를 방문하세요.
--------------------------------------------------------------------------------------
워크로드를 확인하는 동안 문제가 발생했습니다. 자세한 내용을 확인하려면 "dotnet workload update"를 실행하세요.
"콘솔 앱" 템플릿이 성공적으로 생성되었습니다.

생성 후 작업 처리 중...
/Users/kimyohan/Documents/yoda/C-_Study_Book/1부_C#_준비/section01_1_프로그래밍_언어_살펴보기/MiniScore/MiniScore.csproj 복원 중:
복원에 성공했습니다.

% dotnet run
Hello, World!
```

위와 같이 나오게 된다

### VS Code에서 프로젝트 만들고 실행

1. 메뉴 **File -> Open Folder**에서 작업 파일을 둘 상위 폴더를 연다.
2. **Terminal -> New Terminal**을 열고 위의 세 줄(`dotnet new console ...`, `cd MiniScore`, `dotnet run`)을 실행
3. 실행이 되면**File -> Open Folder**로 `MiniScore` 폴더를 다시 연다

**방법 B. 화면에서 만들기 (C# Dev Kit)**

1. 폴더를 연 상태의 Explorer 보기에 **Create .NET Project** 버튼을 누른다. 명령 팔레트에 `.NET: New Project`를 선택해도 같다
2. 템플릿 목록에 **Console App**을 고르고, 저장 위치를 지정한 뒤 프로젝트 이름에 `MiniScore`를 입력
3. 만들어진 `MiniScore.csproj`를 열러 `TargetFramework`가 `net10.0`인지 확인. 화면 방식은 대상 프레임워크를 따로 묻지 않고 설치된 SDK 템플릿을 써서, 값이 다르면 SDK 버전부터 확인

**VS Code에서 실행하고 디버깅**

| 할 것                | 방법                                                                                                                                   |
| -------------------- | -------------------------------------------------------------------------------------------------------------------------------------- |
| 가장 확실하게 실행   | 프로젝트 폴더의 터미널에서 `dotnet run`                                                                                                |
| 편집기에서 바로 실행 | `Program.cs`를 연 상태에 편집기 오른쪽 위 ▶ 버튼 -> **Run project associated with the file**                                           |
| 중단점을 걸고 디버깅 | 줄 번호 왼쪽을 클릭해 빨간 점(중단점)을 만들고 `F5` (**Run -> Start Debugging**). 디버그 구성을 고르라는 창이 뜨면 C# 관련 항목을 선택 |
| 프로젝트 구조 보기   | 왼쪽 사이드바 **Solution Explorer** 보기(C# Dev Kit이 추가)                                                                            |

[VS Code C# 시작하기](https://code.visualstudio.com/docs/csharp/get-started) · [.NET Hello World 튜토리얼](https://dotnet.microsoft.com/learn/dotnet/hello-world-tutorial/edit)

### 어떤 파일을 먼저 열어야 하는 지

| 이름               | 역할                                            |
| ------------------ | ----------------------------------------------- |
| `Program.cs`       | 콘솔 앱의 소스 코드                             |
| `MiniScore.csproj` | 프로젝트 대상 .NET 버전과 빌드 설정을 담는다    |
| `bin/`             | 빌드 후 프로그램을 실행할 때 쓰는 파일이 생성됨 |
| `obj/`             | 복원·빌드 중간 결과가 생성됨                    |

새 콘솔 프로젝트 `MiniScore.csproj`에 다음 같은 설정이 있음

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```

- `OutputType`의 `Exe`는 실행을 시작할 수 있는 프로젝트임을 표시
- `TargetFramework`의 `net10.0`은 프로젝트가 대상으로 하는 .NET 버전
- `ImplicitUsings`가 활성화돼 있으면 자주 사용하는 네임스페이스가 기본으로 가져와진다.
- `Nullable`은 코드에서 참조형 값이 비어 있을 가능성을 분석하는 설정.

### 설치는 됐는데 실행이 막힐 때

| 증상                                              | 확인 방법                                                                                                                                                                                                        |
| ------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `dotnet` 명령을 찾을 수 없음                      | SDK 설치가 완료됐는지 확인하고 터미널을 새로 연다. 이어서 `dotnet --info`로 확인                                                                                                                                 |
| `dotnet --list-sdks`에 아무 SDK도 나오지 않음     | 실행용 런타임만 설치했는 지, SDK 경로나 CPU 아키텍처가 일치하는 지 본다                                                                                                                                          |
| `net10.0` 타깃을 지원하지 않는다는 오류가 나온다  | 선택된 SDK 버전과 상위 폴더의 `global.json`을 확인. Visual Studio를 쓰면 IDE 버전도 본다                                                                                                                         |
| 실행할 프로젝트를 찾지 못함                       | 터미널의 현재 경로가 `MiniScore.csproj`가 있는 폴더인지 확인. 상위 폴더에 `dotnet run --project MiniScore/MiniScore.csproj`로 위치를 지정할 수 있음                                                              |
| 템플릿 기본 문장과 화면에 나온 문장이 다르다      | IDE의 시작 프로젝트와 터미널의 대상 프로젝트가 같은지 확인, `Program.cs`의 출력 문장을 비교                                                                                                                      |
| VS Code 터미널에 `dotnet`을 찾을 수 없음          | SDK를 설치하기 전 열어 둔 터미널일 수 있음. VS Code 터미널을 새로 열고, 그래도 안 되면 VS Code를 완전히 종료한 뒤 다시 실행. 터미널에서 `code .`로 열었으면 VS Code의 **Workspace Trust**(폴더 신뢰) 설정도 확인 |
| `.NET: New Project`가 명령 팔레트에 보이지 않는다 | 확장 목록에 **C# Dev Kit**이 설치되고 활성화돼 있는지 확인. 설치 직후라면 `Developer: Reload Window`로 창을 다시 불러온다. 설치와 로그인 안내가 뜨면 안내를 따른다                                               |
| 코드에 빨간 줄이 계속 남거나 자동 완성이 안된다   | `MiniScore.csproj`가 있는 폴더(또는 그 상위 폴더)를 연 상태인지 확인.                                                                                                                                            |
| `F5`를 눌렀더니 구성을 고르라고 한다              | 디버그 구성이 아직 없을 때 뜨는 안내일 수 있음. C# 관련 항목을 고르면 `.vscode` 폴더에 구성 파일이 만들어 질 수 있고 막히면 `dotnet run`으로 먼저 실행 확인                                                      |

[dotnet new](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-new) · [dotnet run](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-run)
