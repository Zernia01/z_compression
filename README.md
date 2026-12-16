# z_compression

Windows 11을 위한 현대적인 무료 압축·압축 해제 프로그램입니다. 파일은 사용자의 PC에서만 처리되며 계정, 광고, 분석 기능 또는 파일 업로드 기능이 없습니다.

> English instructions are available below.

## 주요 기능

- ZIP, 7Z, TAR, TAR.GZ 압축 파일 생성 및 설치된 WinRAR를 이용한 RAR 생성
- ZIP, 7Z, RAR/RAR5, TAR, GZip, BZip2, XZ, Zstandard 파일 열기·목록 보기·검사·압축 해제
- 압축 파일 안을 폴더처럼 탐색하고 파일을 두 번 클릭하여 열기
- 열린 ZIP·7Z·TAR·TAR.GZ·RAR에 파일을 끌어다 놓아 안전하게 다시 압축
- 파일 및 폴더 드래그 앤 드롭, 검색, 정렬, 진행률 표시와 작업 취소
- 설정에서 압축하기·압축 풀기 단축키를 원하는 단일 키 또는 키 조합으로 지정
- 한국어, 영어, 일본어, 중국어 간체·번체, 국한문혼용 UI
- 라이트·다크·시스템 테마와 저장되는 성능 설정
- 앱 시작 시 GitHub Releases 기반 자동 업데이트 확인 및 SHA-256 검증
- Zip Slip 경로 탈출 방지와 압축 폭탄 완화용 크기·항목 수 제한
- Windows 기본 앱 등록 및 파일·폴더 우클릭 압축 메뉴

### 탐색기 메뉴에서 바로 압축·풀기 (1.1.1)

`설정 > 단축키`를 변경하면 바로 저장되고 탐색기 우클릭 메뉴의 키도 즉시 갱신됩니다. 예를 들어 압축하기를 `U`로 지정하면 메뉴에서 `U`를 눌러 옵션 창 없이 원본 옆에 압축 파일을 만듭니다. 기본값은 ZIP·높은 압축입니다. 압축 풀기는 지정한 메뉴 키로 원본 옆의 파일 이름 폴더에 바로 풉니다. 같은 이름이 있으면 `(2)`, `(3)`을 붙이며 기존 파일과 폴더를 덮어쓰지 않습니다. 작업 중에는 진행 창에서 취소할 수 있고 암호화 파일은 암호를 묻습니다. Delete로 단축키를 해제하면 메뉴의 키도 해제되지만 메뉴 클릭은 계속 사용할 수 있습니다.

Windows 11에서는 `추가 옵션 표시` 메뉴에서 사용하세요. `Shift+F10`으로 이 메뉴를 바로 열 수도 있습니다. 탐색기 기본 메뉴는 문자·숫자 접근 키만 지원하므로 `Ctrl+E`는 앱 안에서 Ctrl+E, 메뉴에서는 E로 사용합니다. F키·기호 키는 앱 안에서만 동작합니다. 앱이 제공하는 두 메뉴의 접근 키가 겹치는 설정은 허용하지 않습니다. 다른 프로그램의 메뉴에 같은 키가 있으면 Windows가 항목을 순환 선택하므로 원하는 항목에서 Enter를 누르세요.

RAR/RAR5 열기·검사·압축 풀기·개별 파일 열기는 WinRAR 설치 없이 지원합니다. 솔리드·분할·암호화 RAR도 지원하며, 분할 파일은 모든 조각을 같은 폴더에 두고 첫 번째 파일을 여세요. 암호화 파일은 필요한 시점에 암호 입력 창이 표시됩니다.

분할 RAR에 파일을 추가하려면 먼저 압축을 푼 뒤 추가할 파일과 함께 새 RAR를 만드세요.

RAR 생성·파일 추가에는 별도로 설치한 [WinRAR](https://www.rarlab.com/download.htm)의 `rar.exe`가 필요합니다. 기본 설치 폴더와 PATH에서 자동으로 찾으며, 다른 위치는 `Z_COMPRESSION_RAR_PATH` 환경 변수로 지정할 수 있습니다. 새 압축 창에서 RAR와 압축 수준을 선택하고 선택적으로 암호를 입력하세요. 암호는 파일 내용과 이름을 보호하며 설정에 저장되지 않습니다. WinRAR 사용에는 해당 제품의 라이선스가 적용됩니다. RAR 도구를 앱에 포함하거나 자동 설치하지 않습니다.

## 설치 및 사용법

1. [Releases](https://github.com/Zernia01/z_compression/releases)에서 최신 `win-x64-setup.exe`를 받습니다.
2. 설치기를 실행합니다. 바탕화면 바로가기가 기본으로 생성됩니다.
3. `새 압축`을 눌러 파일 또는 폴더를 추가하고 ZIP, 7Z, TAR, TAR.GZ, RAR 중 하나를 선택합니다.
4. 기존 압축 파일은 `압축 파일 열기` 또는 드래그 앤 드롭으로 열 수 있습니다.
5. 압축을 풀려면 `압축 풀기`를 누르고 대상 폴더를 선택합니다.
6. 자동 업데이트는 `설정 > 일반 > 자동 업데이트`에서 켜거나 끌 수 있으며, `지금 업데이트 확인`으로 수동 검사할 수 있습니다.
7. CPU 스레드와 작업 우선순위는 `설정 > 성능`에서 선택하며 다음 실행에도 유지됩니다.
8. `설정 > 단축키`에서 압축하기와 압축 풀기 키를 지정할 수 있습니다. 열린 압축 파일에는 도구 모음의 `파일 추가` 또는 드래그 앤 드롭으로 파일을 넣을 수 있습니다.

Windows 11의 우클릭 압축 메뉴는 시스템 설정에 따라 `추가 옵션 표시` 안에 나타날 수 있습니다.

## 개발 빌드

.NET 10 SDK가 필요합니다.

```powershell
dotnet restore z_compression.slnx --configfile NuGet.Config
dotnet build z_compression.slnx -c Release --no-restore
dotnet test tests/ZCompression.Tests/ZCompression.Tests.csproj -c Release --no-build
```

---

## English

z_compression is a modern, free archive manager for Windows 11. All files are processed locally; the app has no accounts, advertising, analytics, or file-upload features.

### Features

- Create ZIP, 7Z, TAR, TAR.GZ, and RAR archives (RAR creation uses an installed WinRAR).
- Open, browse, test, and extract ZIP, 7Z, RAR/RAR5, TAR, GZip, BZip2, XZ, and Zstandard archives.
- Browse an archive like a folder and double-click a file to open it.
- Safely rebuild an open ZIP, 7Z, TAR, TAR.GZ, or RAR archive after files are dropped into it.
- Drag and drop, search, sort, progress reporting, and cancellation.
- Assign a single key or key combination for create/extract shortcuts in Settings.
- Korean, English, Japanese, Simplified/Traditional Chinese, and Korean mixed-script interfaces.
- Light, dark, and system themes with persistent performance settings.
- Automatic update checks through GitHub Releases with package size and SHA-256 verification.
- Zip Slip protection and limits that reduce archive-bomb risk.
- Windows Default Apps registration and an Explorer right-click compression command.

### Quick Explorer menu actions (1.1.1)

Changing a shortcut in Settings saves it and updates the Explorer menu immediately. For example, assigning `U` to compression lets you press U in the context menu to create an archive beside the source without an options dialog (ZIP/high compression by default). The extraction menu key extracts into a sibling folder named after the archive. Existing files and folders are preserved by adding `(2)`, `(3)`, and so on. The progress window allows cancellation; encrypted archives prompt for a password. Clearing a shortcut with Delete removes its menu key while preserving the clickable command.

On Windows 11 use Show more options, or open the classic menu directly with `Shift+F10`. Static Explorer menus support letter/digit mnemonics: Ctrl+E remains Ctrl+E inside the app and uses E in the menu. Function and punctuation keys apply inside the app only. Settings prevent the app's two menu keys from conflicting. If another application's menu uses the same letter, Windows cycles through matching entries; press Enter on the desired entry.

Opening, testing, extracting, and previewing RAR/RAR5 archives works without WinRAR, including solid, multipart, and encrypted archives. Keep all volumes together and open the first volume. The app prompts for passwords when needed.

To add files to a multipart RAR, extract it first and create a new RAR with the additional files.

RAR creation and modification require a separately installed [WinRAR](https://www.rarlab.com/download.htm), subject to its license. The app finds `rar.exe` in the standard installation folders or PATH; set `Z_COMPRESSION_RAR_PATH` for a custom location. Select RAR and a compression level in New archive and optionally enter a password to encrypt both content and names. Passwords are kept only in memory. No RAR tool is bundled or automatically installed.

### Install and use

1. Download the latest `win-x64-setup.exe` from [Releases](https://github.com/Zernia01/z_compression/releases).
2. Run the installer. A desktop shortcut is selected by default.
3. Select `New archive`, add files or folders, and choose ZIP, 7Z, TAR, TAR.GZ, or RAR.
4. Open an existing archive with `Open archive` or drag and drop it onto the window.
5. Select `Extract` and choose a destination folder.
6. Turn update checks on or off under `Settings > General > Automatic updates`, or use `Check for updates now`.
7. CPU thread and operation-priority selections under `Settings > Performance` are saved for future sessions.
8. Assign create/extract keys under `Settings > Shortcuts`. Add files to an open archive with the toolbar or drag and drop.

On Windows 11, the Explorer compression command may appear under `Show more options`.


## AI 사용 안내

이 프로젝트의 개발 및 문서 작성 과정 일부에는 OpenAI의 ChatGPT 및 Codex와 같은 생성형 AI 도구가 보조적으로 사용되었습니다. AI가 생성하거나 제안한 내용은 프로젝트 작성자가 직접 검토·수정하여 적용했습니다.

### AI Assistance

Generative AI tools, including OpenAI ChatGPT and Codex, were used as assistants during parts of this project's development and documentation. AI-generated suggestions and content were reviewed and edited by the project author before being incorporated.

## 드래그 해제 대상 폴더 인식 개선 (1.2.15)

프로그램 밖으로 끌어 압축을 풀 때 최신 탐색기의 UI Automation 정보와 기존 접근성 정보를 함께 사용하고, 중첩된 폴더 뷰와 상세 설명이 붙은 폴더 이름을 인식합니다. 다른 탭이나 다른 항목의 경로로 추측하지 않으며, 자동 확인에 실패하거나 응답이 늦으면 오류 대신 해제할 폴더를 직접 선택할 수 있습니다. 폴더 선택을 취소하면 해제를 시작하지 않습니다. 기존 앱 진행 창과 덮어쓰기 확인은 유지합니다.

## 묶음 압축 이름·불필요한 암호 입력 수정 (1.2.14)

같은 폴더의 여러 파일·폴더를 하나로 압축하면 첫 번째 선택 항목 대신 그 항목들이 들어 있는 폴더명을 사용합니다. 예를 들어 D 폴더 안의 여러 항목은 D.zip이 됩니다. 새 압축 창의 기본 이름에도 적용하며, 같은 이름의 기존 압축은 번호를 붙여 보존합니다.

공통 암호 옵션을 켜도 암호가 없는 압축은 입력창 없이 해제합니다. 암호가 필요한 압축을 처음 만났을 때만 입력받아 나머지 압축에 재사용하며, 다른 암호가 필요한 파일은 다시 입력할 수 있습니다. 일반·우클릭·단축키·일괄 해제에 동일하게 적용합니다.

## 단축키·우클릭의 공통 암호 설정 (1.2.13)

**설정 → 단축키 → 단축키·우클릭 해제 시 공통 암호 사용**을 체크하면 탐색기의 '폴더에 풀기', 메뉴 문자 키, 앱의 압축 풀기 단축키와 일괄 해제에서도 작업 시작 시 암호를 한 번 입력합니다. 선택한 압축 파일·분할 조각을 정리한 뒤 그 암호로 일괄 해제하며, 다른 암호가 필요한 파일은 재입력할 수 있습니다. 취소하면 파일을 풀지 않습니다. 체크 상태만 저장하며 암호는 설정 파일에 저장하지 않습니다.

## 파일명 자동 판별·해제 기본 위치 (1.2.12)

ZIP에 UTF-8로 표시된 이름을 우선 사용하며, 표시가 없는 이름은 파일명 바이트를 표본으로 모아 일본어 CP932, 한국어 CP949, 중국어 GBK·Big5 등의 인코딩을 자동 판별합니다. 목록, 파일 열기, 일반 압축 풀기, 우클릭·단축키·일괄 해제와 분할 ZIP에서 같은 판별을 사용합니다. UTF-8과 레거시 이름이 섞인 ZIP도 UTF-8 항목을 보존합니다. 파일 내용은 인코딩을 판별하기 위해 압축 해제하지 않습니다.

일반 압축 풀기의 위치 선택 창은 최근 폴더 대신 해당 압축 파일이 있는 폴더에서 열립니다. 일괄·공통 암호·우클릭 해제는 각 압축 파일이 있는 폴더에 결과를 만듭니다. 명확한 인코딩 정보가 없는 아주 짧은 이름은 오판할 수 있으므로, 필요하면 **파일명 인코딩**에서 수동으로 선택하세요. 이미 깨진 이름으로 저장된 출력 파일은 원본 압축에서 다시 풀어야 합니다.

## 공통 암호·압축 방식·폴더 정리 (1.2.11)

- **공통 암호로 일괄 해제**: 여러 압축 파일을 선택한 뒤 암호를 한 번 입력합니다. 분할 ZIP·RAR은 같은 폴더의 조각을 찾아 한 번만 해제합니다. 암호가 다르거나 틀린 파일은 다시 입력할 수 있으며 암호는 설정 파일에 저장하지 않습니다.
- **새 압축 → 암호 사용**: 체크 후 암호를 입력하면 ZIP은 AES-256으로, RAR은 설치된 WinRAR로 암호화합니다. 7Z·TAR 등 다른 형식은 암호 생성 대상이 아닙니다. ZIP의 파일명은 암호화하지 않습니다.
- **설정 → 기본 설정 → 최상위 폴더가 하나면 중복 폴더 만들지 않기**: 우클릭·바로 풀기·일괄 해제에서 단일 최상위 폴더는 그대로 꺼냅니다. 여러 항목이나 단일 파일은 기존처럼 압축 파일 이름의 폴더에 풉니다. 충돌 시 번호를 붙여 기존 결과를 보존합니다.
- **전부 하나로 압축하기 / 각각 압축하기**: 탐색기에서 여러 파일·폴더를 선택한 뒤 원하는 우클릭 메뉴를 사용하세요. 앱으로 끌어온 뒤 새 압축 창에서 각각 압축을 체크할 수도 있습니다. 각각 압축은 선택한 최상위 항목마다 파일 하나를 만듭니다. 기본 단축키는 각각 Ctrl+N / Ctrl+I이며 설정에서 변경하면 우클릭 메뉴의 문자 키도 반영됩니다.

## 압축 파일의 파일명 인코딩 (1.2.10)

압축 파일을 열고 위쪽의 **파일명 인코딩** 메뉴에서 일본어 Shift-JIS/CP932, 한국어 CP949, 중국어 GBK·GB18030·Big5 등을 선택할 수 있습니다. 목록을 즉시 새로 읽으며 파일 열기, 압축 풀기, 드래그 해제에도 같은 설정이 적용됩니다. 선택은 앱을 실행하는 동안 해당 압축 파일에만 적용됩니다. ZIP에 UTF-8로 명시된 이름은 그대로 읽습니다.

## 대용량 ZIP·용량 제한 제거 (1.2.9)

ZIP 생성·파일 추가 시 ZIP64 헤더 공간을 확보하여 단일 파일이나 전체 압축 파일이 4GB를 넘어도 저장할 수 있습니다. 작은 ZIP의 UTF-8 파일명과 생성 후 CRC 검증은 유지합니다. 일반 압축 해제와 밖으로 드래그하여 풀기에 있던 100GB 용량 제한도 제거했습니다. 실제 최대 크기는 저장 장치의 남은 공간과 파일 시스템·압축 형식의 한계를 따릅니다. FAT32 저장 장치는 파일 하나를 4GB 이상 저장할 수 없으므로 대용량 ZIP은 NTFS 또는 exFAT 저장 장치에 저장하세요.

## 긴 경로 드래그 해제·ZIP 생성 검증 (1.2.8)

압축 파일을 밖으로 끌어 풀 때 전체 상대 경로가 260자를 넘는다는 이유로 `Windows virtual file` 오류가 나던 제한을 제거했습니다. Windows 드래그 화면에는 최상위 이름만 제공하고, 앱이 원래의 전체 경로로 직접 해제합니다. Windows에서 만들 수 없는 이름은 압축 손상 대신 해당 이름을 포함한 경로 오류로 안내합니다.

ZIP 생성 시 압축 스트림을 완전히 닫고 저장 버퍼를 플러시한 뒤, 별도 ZIP 리더로 전체 내용을 읽어 CRC·항목 수·파일 크기를 검사합니다. 검사가 통과한 뒤에만 최종 파일을 교체하고 100% 완료를 알립니다. 검사 중에는 진행 창에 검사 상태가 표시되며 취소도 가능합니다. 실패·취소 시 기존 압축 파일은 보존됩니다. 검사를 위해 ZIP 내용을 한 번 더 읽으므로 압축 완료까지 걸리는 시간은 파일 구성에 따라 늘어날 수 있습니다.

## 업데이트·휴대폰 ZIP 호환성·해제 성능 (1.2.7)

새로 만드는 ZIP의 로컬 헤더와 중앙 디렉터리에 UTF-8 파일명 표기를 명시합니다. 일본어·중국어·한글 이름을 레거시 인코딩으로 추측하는 리더에서도 올바르게 구분할 수 있습니다. 기존 ZIP은 이 버전에서 다시 압축해야 적용됩니다.

업데이트 확인과 다운로드의 일시적 네트워크·서버 오류는 최대 3회 시도하고 SHA-256 검증을 유지합니다. 파일을 교체하기 전에 대상 파일 전체를 백업하며, 파일 잠금 재시도와 실패 시 복원을 지원합니다. 교체 성공 후 임시 파일 정리 실패가 설치를 되돌리지 않도록 수정했습니다. 필요한 경우 설치 폴더 권한 상승을 요청하고, 실패 원인은 로컬 `logs/update-error.log`에 기록합니다.

압축 해제 출력 버퍼는 작은 파일에 맞게 줄이고 진행 알림은 약 100ms 간격으로 제한합니다. 시간 정보는 열린 파일 핸들로 설정해 파일을 다시 여는 비용을 줄였습니다. 로컬의 작은 파일 2,000개 측정에서 1,271ms → 879ms, 메모리 할당량 약 2,013MB → 19MB로 줄었습니다. 저장 장치와 파일 구성에 따라 차이가 납니다.

## 분할 RAR 해제 개선 (1.2.6)

`이름.part1.rar`, `.part2.rar` 형식은 같은 폴더에서 모든 조각을 찾아 번호순으로 연결합니다. 번호 자릿수가 섞인 이름도 처리하며, 두 번째 이후 조각을 열거나 여러 조각을 일괄 선택해도 첫 조각부터 한 번만 해제합니다. 출력 폴더 이름에서는 `.part1`을 제외합니다. 중간 번호 누락·중복과 불완전한 마지막 조각은 해제 전에 확인 문구로 알립니다. 누락되었거나 완전히 내려받지 못한 조각은 다시 준비해야 합니다.

## 분할 압축 (1.2.5)

`새 압축` 창에서 `분할 압축`을 선택하고 조각 하나의 최대 용량을 MB 또는 GB로 지정하세요(1 MB = 1024 × 1024바이트). ZIP·7Z·TAR·TAR.GZ와 기존 WinRAR 연동 RAR 생성에 적용되며 `이름.zip.001`, `.002`와 같은 바이트 분할 파일을 만듭니다. RAR도 `.rar.001` 형식이며 WinRAR의 `.part1.rar` 형식과 구분됩니다. 모든 조각을 같은 폴더에 둔 뒤 첫 번째 `.001` 파일을 열거나 압축 풀기를 실행하세요. 조각들을 함께 선택해 일괄 해제해도 한 번만 처리합니다.

압축·분할 중 진행률과 취소를 지원하고, 같은 이름의 기존 조각은 덮어쓰지 않습니다. 생성 시 완성된 압축 파일과 조각을 준비하는 임시 디스크 공간이 필요합니다. 압축 해제는 조각들을 이어 읽으며 별도의 완성본 파일을 만들지 않습니다. 분할 파일에 내용을 추가하려면 먼저 압축을 풀고 새로 압축하세요.

## 파일 작업 오류 수정 (1.2.3)

선택한 폴더 안에 같은 이름의 기존 압축 파일이 있어도 결과 파일을 다시 입력으로 읽지 않습니다. 새 압축 파일은 임시 파일에 완성한 뒤 기존 결과와 교체하며, 실패·취소 시 기존 결과를 보존합니다. 압축 입력 및 압축 해제 출력 파일의 일시적인 사용 충돌은 최대 약 2초 동안 재시도하고, 중지 요청은 즉시 반영합니다. 해결되지 않은 오류에는 상세 원인도 표시합니다.

## 여러 항목 압축·일괄 압축 풀기 (1.2.2)

탐색기에서 여러 폴더·파일을 선택해 우클릭하면 `z_compression으로 바로 압축`을 사용할 수 있습니다. 선택한 항목을 하나의 압축 파일로 만듭니다. 여러 압축 파일을 선택해 `z_compression으로 폴더에 풀기`를 누르면 각각 원본 압축 파일 옆에 이름별 폴더를 만들어 순서대로 압축 해제합니다. 앱 왼쪽의 `여러 압축 풀기`에서는 파일들을 선택하고 공통 출력 위치를 지정할 수 있습니다. 같은 이름의 결과 폴더는 `(2)`, `(3)`을 붙여 보존하며, 전체 작업은 한 진행 창에서 확인·중지할 수 있습니다. 암호가 필요한 파일은 개별적으로 암호를 요청합니다.

업데이트 확인은 최신 manifest를 직접 요청하며, 확인·다운로드·설치 준비 상태와 취소 버튼을 표시합니다. 패키지 압축 해제는 UI 스레드 밖에서 실행하고 SHA-256 검증을 유지합니다.

## 사각형으로 선택해 꺼내기 (1.2.1)

압축 파일 목록의 빈 공간에서 마우스 왼쪽 버튼을 누르고 끌면 사각형 범위에 들어오는 파일·폴더가 함께 선택됩니다. 버튼을 놓고 선택된 항목 하나를 바탕화면이나 탐색기 폴더로 끌어놓으면 선택한 항목 전체를 그 위치에 압축 해제합니다. Ctrl을 누르고 사각형을 그리면 기존 선택에 추가하며, Esc로 진행 중인 사각형 선택을 취소할 수 있습니다. 압축 해제 진행은 프로그램의 진행 창에서 표시됩니다.

## 기본 압축 설정 (1.2.0)

설정의 **기본 설정**에서 기본 압축 형식과 압축 수준을 선택할 수 있습니다. 저장한 수준은 새 압축 창의 초기 선택, 탐색기에서 바로 압축, 기존 압축에 파일 추가에 적용되며 다시 실행해도 유지됩니다. 압축 안 함·매우 빠름·빠름·보통·높음·최고의 6단계를 지원합니다. 새 압축 창에서 이번 작업의 수준을 바꾸어도 저장된 기본값은 바뀌지 않습니다.

In **Settings → Defaults**, choose the default archive format and compression level. Saved defaults initialize new archive dialogs and apply to quick compression and archive updates. Per-operation overrides do not change saved defaults.

## Privacy and license

Settings are stored as UTF-8 JSON under `%LOCALAPPDATA%\z_compression`. Update checks only contact this repository's GitHub Releases API. Downloaded update packages must match the manifest size and SHA-256 hash before installation.

Licensed under the [MIT License](LICENSE). Third-party notices are in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

### 파일 형식 아이콘 (1.1.2)

ZIP은 파란색, RAR은 보라색, 7Z는 회색의 전용 아이콘을 사용합니다. 설치 파일과 포터블 배포에 아이콘이 포함되며 앱 실행 시 파일 형식 등록을 갱신합니다. 이전 공통 아이콘이 계속 표시되면 설정의 기본 앱 선택에서 ZIP·RAR·7Z를 z_compression에 다시 연결하세요.

### 탐색기 새로고침 수정 (1.1.3)

실행할 때 파일 연결과 메뉴의 현재 값을 확인하고, 변경된 값만 기록합니다. 등록 내용이 같으면 탐색기에 갱신 알림을 보내지 않습니다. 최초 등록, 설치 경로 변경, 메뉴 단축키 변경 등 실제 변경이 있을 때만 알림을 한 번 보냅니다.

### Archive format icons (1.1.2)

ZIP uses the blue icon, RAR the purple icon, and 7Z the gray icon. Both installed and portable packages include the icons and refresh registration on startup. If the old shared icon remains, use the default-app action in Settings to associate each format with z_compression again.

### Explorer refresh fix (1.1.3)

Startup compares existing file associations and menu values and writes only changes. Unchanged registration sends no Explorer refresh notification. First registration, installation path changes, and menu shortcut changes send a single notification after registration completes.

### 밖으로 끌어서 압축 풀기 (1.1.4)

압축 파일 안에서 파일·폴더를 선택한 뒤 바탕화면이나 탐색기 폴더로 끌어놓으면 해당 위치로 복사됩니다. Ctrl·Shift로 여러 항목을 선택할 수 있고, 폴더는 하위 내용과 빈 폴더까지 함께 풀립니다. 현재 보고 있는 폴더 기준으로 이름을 유지하며, 원본 압축 파일은 그대로 보존됩니다. 받는 프로그램이 파일 데이터를 요청할 때 선택 항목을 임시 폴더에 풀고 Windows 파일 드래그로 전달합니다. 준비 중에는 진행 표시·암호 입력·취소를 지원하고, 이름 충돌은 탐색기의 복사 대화상자에서 처리합니다.

### Drag files out to extract (1.1.4)

Select files or folders inside an archive and drag them to the desktop or an Explorer folder. Ctrl/Shift multi-selection, nested contents, and empty folders are supported. Names are relative to the currently viewed archive folder; the original archive stays intact. When the target requests file data, selected entries are extracted to a temporary folder and passed through Windows file drag-and-drop. Preparation supports progress, passwords, and cancellation; Explorer handles destination name conflicts.

### 드래그 멈춤 수정 (1.1.5)

드래그 데이터 요청 중 압축 해제와 UI 대기를 수행하던 코드를 제거했습니다. 먼저 비동기로 선택 항목을 준비한 뒤 완성된 파일 목록만 탐색기에 전달합니다. 준비 중 마우스를 놓았다면 준비 완료 안내 후 같은 항목을 다시 끌어놓으세요. 같은 선택은 준비된 파일을 재사용합니다.

### Drag freeze fix (1.1.5)

Selected entries are prepared asynchronously before starting Windows drag-and-drop. File data requests perform no extraction or UI dispatch. If you release the mouse while preparation is running, wait for the ready message and drag the same selection again; completed files are reused.

### 드래그 압축 풀기 진행 창 중복 수정 (1.1.8)

밖으로 끌어 놓으면 바탕화면이나 탐색기의 대상 폴더를 확인하고 앱이 그 위치에 직접 압축을 풉니다. 탐색기의 복사 작업을 시작하지 않으므로 z_compression 진행 창만 표시됩니다. 진행률·속도·남은 시간, 백그라운드·중지 버튼을 사용할 수 있습니다. 빈 공간은 열린 폴더, 폴더 항목은 해당 폴더를 대상으로 합니다. 큰 제목을 끌면 압축 파일 이름의 폴더에 전체 내용을 풉니다. 미리 압축을 풀지 않으며 원본을 순서대로 읽습니다. 같은 이름의 파일이 있으면 덮어쓰기 전에 확인합니다.

### 드래그 압축 풀기 진행 창 (1.1.7)

파일 목록이나 큰 압축 파일 제목을 밖으로 끌어 놓으면 기존 압축 풀기 진행 창에서 진행률, 현재 파일, 파일 수, 처리 용량, 속도, 경과 시간과 남은 시간을 표시합니다. 백그라운드와 중지 버튼도 사용할 수 있습니다. 파일을 미리 풀지 않고 목적지에서 읽을 때 전달하며, 읽기 세션과 솔리드 사전을 재사용하고 원본 파일 순서를 유지해 반복 읽기를 줄입니다. 다시 읽거나 스트림을 복제해도 진행 용량을 중복 계산하지 않습니다.

### 놓으면서 압축 풀기 (1.1.6)

미리 풀거나 임시 파일을 준비하지 않고 Windows 가상 파일(FileGroupDescriptorW / FileContents)로 전달합니다. 드래그 중에는 파일 정보만 제공하며, 놓은 뒤 탐색기가 내용을 읽으면 압축 파일에서 스트리밍으로 풀어 목적지에 기록합니다. 여러 파일·폴더, 한글 이름, 빈 폴더를 지원합니다. 파일 전달은 UI와 분리되고 비동기 전송을 지원하며, 진행·동일 이름 처리·취소는 탐색기의 복사 창에서 수행합니다. 암호가 필요한 항목은 드래그 전 암호를 입력합니다. 원본 압축 파일은 유지됩니다. 가상 파일을 받지 못하는 프로그램에는 끌어놓을 수 없습니다.

### Extract while dropping (1.1.6)

Archive selections are offered as Windows virtual files (FileGroupDescriptorW / FileContents), with no pre-extraction or expanded temporary files. Dragging exposes metadata only; when Explorer reads dropped contents, entry streams decompress directly into its destination copy. File transfer is isolated from the UI and supports asynchronous operation. Explorer manages progress, name conflicts, and cancellation. Files, folders, Unicode names, and empty folders are supported. Encrypted selections prompt for a password before dragging; the original archive remains unchanged. Targets must support virtual file streams.

압축 파일의 큰 제목도 끌어낼 수 있습니다. 제목을 끌면 현재 하위 폴더나 검색 결과와 관계없이 전체 내용을 압축 파일 이름의 폴더로 전달합니다(예: Codex.zip → Codex 폴더).

Dragging the large archive title exports the complete archive into a folder named after it (Codex.zip → Codex), regardless of the current subfolder or search.
